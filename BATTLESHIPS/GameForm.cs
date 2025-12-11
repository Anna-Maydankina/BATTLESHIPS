using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Threading;
using System.Windows.Forms;

namespace BATTLESHIPS
{
    public partial class GameForm : Form
    {
        private const int CellSize = 25;
        private const int Port = 5000;
        private const int LabelSize = 20;

        private Button[,] myButtons = new Button[GameField.Size, GameField.Size];
        private Button[,] enemyButtons = new Button[GameField.Size, GameField.Size];

        private Label[] myLetters = new Label[GameField.Size];
        private Label[] myNumbers = new Label[GameField.Size];
        private Label[] enemyLetters = new Label[GameField.Size];
        private Label[] enemyNumbers = new Label[GameField.Size];

        private BattleController controller = new BattleController();
        private NetworkController network;

        private bool isHost;
        private AppState state = AppState.Idle;

        private bool manualSetupMode = false;
        private Dictionary<int, int> remainingShips = new Dictionary<int, int>();
        private Dictionary<Point, ShipInfo> shipCells = new Dictionary<Point, ShipInfo>();

        private Point? lastShotPoint = null;
        private bool suppressNextDisconnectMessage = false;
        private string localIp = "Unknown";

        private Form2 loseForm;
        private Form3 winForm;

        private struct ShipInfo
        {
            public int StartX;
            public int StartY;
            public int Length;
            public bool Horizontal;
        }

        private List<ShipInfo> destroyedShips = new List<ShipInfo>();
        private bool isDragging = false;
        private ShipInfo? draggedShip;
        private Point dragStartCell;
        private Point dragOffset;
        private List<Point> originalShipCells = new List<Point>();
        private Point lastDragPosition;
        private Point lastMousePosition;

        public GameForm()
        {
            InitializeComponent();
            SetupForm();

            loseForm = new Form2();
            winForm = new Form3();

            loseForm.RestartRequested += OnRestartGame;
            loseForm.ReturnToMenuRequested += OnReturnToMenu;
            winForm.RestartRequested += OnRestartGame;
            winForm.ReturnToMenuRequested += OnReturnToMenu;
        }

        private void SetupForm()
        {
            _txtIp.Text = "";

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            localIp = GetLocalIPv4();
            try
            {
                _lblMyIp.Text = $"Ваш IP: {localIp}";
            }
            catch { }

            CreateBoards();
            PrepareEmptyBoards();
            SetState(AppState.Idle, "ГДЕ СОЕДИНЕНИЕ?!");

            try
            {
                _cmbShipSize.Enabled = false;
                _cmbShipSize.Items.Clear();
                _cmbShipSize.Visible = false;
            }
            catch { }
        }

        private string GetLocalIPv4()
        {
            try
            {
                string hostName = Dns.GetHostName();
                var hostEntry = Dns.GetHostEntry(hostName);

                foreach (var a in hostEntry.AddressList)
                {
                    if (a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork &&
                        !IPAddress.IsLoopback(a))
                    {
                        return a.ToString();
                    }
                }

                return "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        private void SetState(AppState newState, string statusText = null)
        {
            state = newState;

            switch (state)
            {
                case AppState.Idle:
                    _btnHost.Enabled = true;
                    _btnJoin.Enabled = true;
                    _txtIp.Enabled = true;
                    _btnCancel.Enabled = true;
                    _btnEndGame.Enabled = false;
                    break;

                case AppState.WaitingForConnection:
                    _btnHost.Enabled = false;
                    _btnJoin.Enabled = false;
                    _txtIp.Enabled = false;
                    _btnCancel.Enabled = true;
                    _btnEndGame.Enabled = false;
                    break;

                case AppState.Connected:
                    _btnHost.Enabled = false;
                    _btnJoin.Enabled = false;
                    _txtIp.Enabled = false;
                    _btnCancel.Enabled = false;
                    _btnEndGame.Enabled = true;
                    break;
            }

            if (statusText != null)
                _lblStatus.Text = statusText;
        }

        private void CreateBoards()
        {
            _panelMyBoard.Controls.Clear();
            _panelEnemyBoard.Controls.Clear();

            _panelMyBoard.BackColor = Color.LightPink;
            _panelEnemyBoard.BackColor = Color.LightPink;

            _panelMyBoard.Padding = new Padding(LabelSize, LabelSize, 0, 0);
            _panelEnemyBoard.Padding = new Padding(LabelSize, LabelSize, 0, 0);
            _panelMyBoard.MouseMove += PanelMyBoard_MouseMove;
            _panelMyBoard.MouseUp += PanelMyBoard_MouseUp;

            for (int i = 0; i < GameField.Size; i++)
            {
                myLetters[i] = new Label
                {
                    Width = CellSize,
                    Height = LabelSize,
                    Left = i * CellSize + LabelSize,
                    Top = 0,
                    Text = ((char)('A' + i)).ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Font = new Font("Arial", 8, FontStyle.Bold)
                };
                _panelMyBoard.Controls.Add(myLetters[i]);
            }

            for (int i = 0; i < GameField.Size; i++)
            {
                myNumbers[i] = new Label
                {
                    Width = LabelSize,
                    Height = CellSize,
                    Left = 0,
                    Top = i * CellSize + LabelSize,
                    Text = (i + 1).ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Font = new Font("Arial", 8, FontStyle.Bold)
                };
                _panelMyBoard.Controls.Add(myNumbers[i]);
            }

            for (int i = 0; i < GameField.Size; i++)
            {
                enemyLetters[i] = new Label
                {
                    Width = CellSize,
                    Height = LabelSize,
                    Left = i * CellSize + LabelSize,
                    Top = 0,
                    Text = ((char)('A' + i)).ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Font = new Font("Arial", 8, FontStyle.Bold)
                };
                _panelEnemyBoard.Controls.Add(enemyLetters[i]);
            }

            for (int i = 0; i < GameField.Size; i++)
            {
                enemyNumbers[i] = new Label
                {
                    Width = LabelSize,
                    Height = CellSize,
                    Left = 0,
                    Top = i * CellSize + LabelSize,
                    Text = (i + 1).ToString(),
                    TextAlign = ContentAlignment.MiddleCenter,
                    BackColor = Color.Transparent,
                    Font = new Font("Arial", 8, FontStyle.Bold)
                };
                _panelEnemyBoard.Controls.Add(enemyNumbers[i]);
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    var btn = new Button
                    {
                        Width = CellSize,
                        Height = CellSize,
                        Left = x * CellSize + LabelSize,
                        Top = y * CellSize + LabelSize,
                        Enabled = false,
                        BackColor = Color.LightBlue,
                        Margin = new Padding(0),
                        Padding = new Padding(0),
                        FlatStyle = FlatStyle.Flat,
                        Tag = new Point(x, y),
                        ContextMenuStrip = new ContextMenuStrip()
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                    btn.MouseDown += MyBoardButton_MouseDown;
                    btn.Click += MyBoardButton_Click;
                    myButtons[x, y] = btn;
                    _panelMyBoard.Controls.Add(btn);
                }
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    var btn = new Button
                    {
                        Width = CellSize,
                        Height = CellSize,
                        Left = x * CellSize + LabelSize,
                        Top = y * CellSize + LabelSize,
                        BackColor = Color.LightBlue,
                        Tag = new Point(x, y),
                        Margin = new Padding(0),
                        Padding = new Padding(0),
                        FlatStyle = FlatStyle.Flat
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);

                    btn.Click += EnemyButton_Click;
                    enemyButtons[x, y] = btn;
                    _panelEnemyBoard.Controls.Add(btn);
                }
            }

            _panelMyBoard.PerformLayout();
            _panelEnemyBoard.PerformLayout();
        }

        // Обработка нажатия мыши на клетке 
        private void MyBoardButton_MouseDown(object sender, MouseEventArgs e)
        {
            if (!manualSetupMode)
                return;

            Button btn = sender as Button;
            if (btn == null) return;

            var p = (Point)btn.Tag;
            int x = p.X;
            int y = p.Y;

            if (controller.PlayerField.GetCell(x, y) != CellStatus.Ship)
                return;

            var shipInfo = FindShipAt(x, y);
            if (!shipInfo.HasValue)
                return;

            if (e.Button == MouseButtons.Left)
            {
                StartDragging(shipInfo.Value, x, y);
                lastMousePosition = Control.MousePosition;
            }
            else if (e.Button == MouseButtons.Right)
            {
                var info = shipInfo.Value;

                if (!CanRotateShip(info))
                {
                    MessageBox.Show("Здесь нельзя вертеть корабль!",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                RemoveShipFromField(info);

                ShipInfo newInfo = new ShipInfo
                {
                    StartX = info.StartX,
                    StartY = info.StartY,
                    Length = info.Length,
                    Horizontal = !info.Horizontal
                };

                bool placed = PlaceShip(newInfo);

                if (!placed)
                {
                    PlaceShip(info);
                    MessageBox.Show("Не удалось повернуть корабль!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // Обработка перемещения мыши по панели 
        private void PanelMyBoard_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDragging || !draggedShip.HasValue)
                return;
            Point currentMousePos = Control.MousePosition;

            if (Math.Abs(currentMousePos.X - lastMousePosition.X) < 2 &&
                Math.Abs(currentMousePos.Y - lastMousePosition.Y) < 2)
                return;

            lastMousePosition = currentMousePos;
            Point mousePoint = _panelMyBoard.PointToClient(Control.MousePosition);
            int adjustedX = mousePoint.X - LabelSize;
            int adjustedY = mousePoint.Y - LabelSize;

            int cellX = adjustedX / CellSize;
            int cellY = adjustedY / CellSize;
            if (cellX < 0 || cellX >= GameField.Size || cellY < 0 || cellY >= GameField.Size)
                return;
            int newStartX = cellX - dragOffset.X;
            int newStartY = cellY - dragOffset.Y;
            if (newStartX < 0 || newStartY < 0)
                return;

            if (draggedShip.Value.Horizontal)
            {
                if (newStartX + draggedShip.Value.Length > GameField.Size)
                    return;
            }
            else
            {
                if (newStartY + draggedShip.Value.Length > GameField.Size)
                    return;
            }
            if (lastDragPosition.X == newStartX && lastDragPosition.Y == newStartY)
                return;

            lastDragPosition = new Point(newStartX, newStartY);
            ShowDragPreview(newStartX, newStartY, draggedShip.Value);
        }

        private void PanelMyBoard_MouseUp(object sender, MouseEventArgs e)
        {
            if (isDragging && e.Button == MouseButtons.Left)
            {
                FinishDragging();
            }
        }

        //Перемещение кораблей
        private void StartDragging(ShipInfo shipInfo, int clickX, int clickY)
        {
            isDragging = true;
            draggedShip = shipInfo;
            dragStartCell = new Point(shipInfo.StartX, shipInfo.StartY);
            dragOffset = new Point(clickX - shipInfo.StartX, clickY - shipInfo.StartY);

            originalShipCells.Clear();
            for (int i = 0; i < shipInfo.Length; i++)
            {
                int cx = shipInfo.Horizontal ? shipInfo.StartX + i : shipInfo.StartX;
                int cy = shipInfo.Horizontal ? shipInfo.StartY : shipInfo.StartY + i;
                originalShipCells.Add(new Point(cx, cy));
            }

            RemoveShipFromField(shipInfo);

            _panelMyBoard.Capture = true;

            _lblStatus.Text = "Переместите корабль в нужную позицию и отпустите кнопку мыши.";
        }

        private void ShowDragPreview(int newStartX, int newStartY, ShipInfo shipInfo)
        {
            ClearDragPreview();

            ShipInfo previewInfo = new ShipInfo
            {
                StartX = newStartX,
                StartY = newStartY,
                Length = shipInfo.Length,
                Horizontal = shipInfo.Horizontal
            };

            bool canPlace = CanPlaceShipHere(previewInfo, originalShipCells);
            for (int i = 0; i < shipInfo.Length; i++)
            {
                int cx = shipInfo.Horizontal ? newStartX + i : newStartX;
                int cy = shipInfo.Horizontal ? newStartY : newStartY + i;

                if (cx >= 0 && cx < GameField.Size && cy >= 0 && cy < GameField.Size)
                {
                    myButtons[cx, cy].BackColor = canPlace ? Color.LightGreen : Color.LightCoral;
                }
            }
        }

        private void ClearDragPreview()
        {
            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    if (controller.PlayerField.GetCell(x, y) == CellStatus.Ship)
                    {
                        myButtons[x, y].BackColor = Color.Gold;
                    }
                    else if (myButtons[x, y].BackColor == Color.LightGreen ||
                             myButtons[x, y].BackColor == Color.LightCoral)
                    {
                        myButtons[x, y].BackColor = Color.LightBlue;
                    }
                }
            }
        }

        private void FinishDragging()
        {
            if (!isDragging || !draggedShip.HasValue)
                return;
            _panelMyBoard.Capture = false;

            ClearDragPreview();
            if (lastDragPosition.X == -1 && lastDragPosition.Y == -1)
            {
                ReturnShipToOriginalPosition();
                return;
            }

            int newStartX = lastDragPosition.X;
            int newStartY = lastDragPosition.Y;
            ShipInfo newInfo = new ShipInfo
            {
                StartX = newStartX,
                StartY = newStartY,
                Length = draggedShip.Value.Length,
                Horizontal = draggedShip.Value.Horizontal
            };

            bool canPlace = CanPlaceShipHere(newInfo, originalShipCells);

            if (canPlace)
            {
                bool placed = PlaceShip(newInfo);
                if (!placed)
                {
                    MessageBox.Show("Не удалось переместить корабль!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ReturnShipToOriginalPosition();
                }
                else
                {
                    _lblStatus.Text = "Корабль успешно перемещен.";
                }
            }
            else
            {
                MessageBox.Show("Нельзя подвинуть корабль сюда!",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ReturnShipToOriginalPosition();
            }
            ResetDraggingState();
        }

        private void ReturnShipToOriginalPosition()
        {
            if (!draggedShip.HasValue)
                return;

            PlaceShip(draggedShip.Value);
            _lblStatus.Text = "Корабль возвращен на исходную позицию.";
        }

        private void ResetDraggingState()
        {
            isDragging = false;
            draggedShip = null;
            dragStartCell = Point.Empty;
            dragOffset = Point.Empty;
            originalShipCells.Clear();
            lastDragPosition = new Point(-1, -1);
            lastMousePosition = Point.Empty;
        }

        // Проверка возможности поворота корабля 
        private bool CanRotateShip(ShipInfo info)
        {
            if (info.Horizontal) 
            {
                if (info.StartY + info.Length > GameField.Size)
                    return false;
            }
            else 
            {
                if (info.StartX + info.Length > GameField.Size)
                    return false;
            }

            ShipInfo rotatedInfo = new ShipInfo
            {
                StartX = info.StartX,
                StartY = info.StartY,
                Length = info.Length,
                Horizontal = !info.Horizontal
            };

            List<Point> currentShipCells = new List<Point>();
            for (int i = 0; i < info.Length; i++)
            {
                int cx = info.Horizontal ? info.StartX + i : info.StartX;
                int cy = info.Horizontal ? info.StartY : info.StartY + i;
                currentShipCells.Add(new Point(cx, cy));
            }

            return CanPlaceShipHere(rotatedInfo, currentShipCells);
        }

        // Проверка возможности размещения корабля в заданной позиции
        private bool CanPlaceShipHere(ShipInfo info, List<Point> ignoreCells = null)
        {
            for (int i = 0; i < info.Length; i++)
            {
                int cx = info.Horizontal ? info.StartX + i : info.StartX;
                int cy = info.Horizontal ? info.StartY : info.StartY + i;

                if (cx < 0 || cx >= GameField.Size || cy < 0 || cy >= GameField.Size)
                    return false;

                bool isIgnored = ignoreCells != null && ignoreCells.Contains(new Point(cx, cy));

                if (!isIgnored)
                {
                    if (controller.PlayerField.GetCell(cx, cy) == CellStatus.Ship)
                        return false;
                }

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;

                        if (nx >= 0 && nx < GameField.Size && ny >= 0 && ny < GameField.Size)
                        {
                            bool isNeighborIgnored = ignoreCells != null && ignoreCells.Contains(new Point(nx, ny));

                            if (!isNeighborIgnored)
                            {
                                if (controller.PlayerField.GetCell(nx, ny) == CellStatus.Ship)
                                    return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        //Вспомогательные методы для работы с кораблями
        private ShipInfo? FindShipAt(int x, int y)
        {
            foreach (var kvp in shipCells)
            {
                var info = kvp.Value;
                for (int i = 0; i < info.Length; i++)
                {
                    int cx = info.Horizontal ? info.StartX + i : info.StartX;
                    int cy = info.Horizontal ? info.StartY : info.StartY + i;
                    if (cx == x && cy == y)
                    {
                        return info;
                    }
                }
            }
            return null;
        }

        private void RemoveShipFromField(ShipInfo info)
        {
            for (int i = 0; i < info.Length; i++)
            {
                int cx = info.Horizontal ? info.StartX + i : info.StartX;
                int cy = info.Horizontal ? info.StartY : info.StartY + i;

                controller.PlayerField.ClearCell(cx, cy);
                shipCells.Remove(new Point(cx, cy));
                myButtons[cx, cy].BackColor = Color.LightBlue;
            }
        }

        private bool PlaceShip(ShipInfo info)
        {
            bool placed = controller.PlayerField.TryDeployShip(
                info.StartX, info.StartY, info.Length, info.Horizontal);

            if (placed)
            {
                for (int i = 0; i < info.Length; i++)
                {
                    int cx = info.Horizontal ? info.StartX + i : info.StartX;
                    int cy = info.Horizontal ? info.StartY : info.StartY + i;
                    shipCells[new Point(cx, cy)] = info;
                    myButtons[cx, cy].BackColor = Color.Gold;
                }
            }

            return placed;
        }

        // Подготовка пустых полей
        private void PrepareEmptyBoards()
        {
            manualSetupMode = false;
            controller.ResetState();
            lastShotPoint = null;
            shipCells.Clear();
            destroyedShips.Clear();
            ResetDraggingState();

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    myButtons[x, y].BackColor = Color.LightBlue;
                    myButtons[x, y].Enabled = false;
                }
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    enemyButtons[x, y].BackColor = Color.LightBlue;
                }
            }

            try
            {
                _cmbShipSize.Enabled = false;
                _cmbShipSize.Items.Clear();
                _cmbShipSize.Visible = false;
            }
            catch { }

            _lblStatus.Text = " НЕТ СОЕДИНЕНИЯ!!!!!!!!!";
        }

        //Случайная расстановка флота
        private void PrepareRandomFleet()
        {
            manualSetupMode = false;
            shipCells.Clear();
            destroyedShips.Clear();
            ResetDraggingState();
            controller.PrepareRandomFleet();
            lastShotPoint = null;

            CollectShipInfo();

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    var cell = controller.PlayerField.GetCell(x, y);
                    myButtons[x, y].BackColor =
                        (cell == CellStatus.Ship) ? Color.Gold : Color.LightBlue;
                    myButtons[x, y].Enabled = false;
                }
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    enemyButtons[x, y].BackColor = Color.LightBlue;
                }
            }

            _lblStatus.Text = "ФЛОТ ГОТОВ!!!!! ПАРА БОМБИТЬ ВРАГА!";
        }

        //  Сбор информации о кораблях на поле 
        private void CollectShipInfo()
        {
            shipCells.Clear();
            bool[,] visited = new bool[GameField.Size, GameField.Size];

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    if (!visited[x, y] && controller.PlayerField.GetCell(x, y) == CellStatus.Ship)
                    {
                        int startX = x;
                        int startY = y;
                        int length = 1;
                        bool horizontal = true;

                        if (x < GameField.Size - 1 && controller.PlayerField.GetCell(x + 1, y) == CellStatus.Ship)
                        {
                            while (startX + length < GameField.Size &&
                                   controller.PlayerField.GetCell(startX + length, y) == CellStatus.Ship)
                            {
                                length++;
                            }
                        }
                        else
                        {
                            horizontal = false;
                            while (startY + length < GameField.Size &&
                                   controller.PlayerField.GetCell(x, startY + length) == CellStatus.Ship)
                            {
                                length++;
                            }
                        }

                        ShipInfo info = new ShipInfo
                        {
                            StartX = startX,
                            StartY = startY,
                            Length = length,
                            Horizontal = horizontal
                        };

                        for (int i = 0; i < length; i++)
                        {
                            int cx = horizontal ? startX + i : startX;
                            int cy = horizontal ? startY : startY + i;
                            shipCells[new Point(cx, cy)] = info;
                            visited[cx, cy] = true;
                        }
                    }
                }
            }
        }

        //Проверка уничтожения корабля и отметка клеток вокруг
        private void CheckAndMarkDestroyedShip(int x, int y, bool isMyField)
        {
            var shipInfo = FindShipAt(x, y);
            if (!shipInfo.HasValue)
                return;

            var info = shipInfo.Value;

            if (destroyedShips.Contains(info))
                return;

            bool allHit = true;
            for (int i = 0; i < info.Length; i++)
            {
                int cx = info.Horizontal ? info.StartX + i : info.StartX;
                int cy = info.Horizontal ? info.StartY : info.StartY + i;

                var cell = isMyField ? controller.PlayerField.GetCell(cx, cy) :
                                       controller.OpponentField.GetCell(cx, cy);

                if (cell != CellStatus.Hit)
                {
                    allHit = false;
                    break;
                }
            }

            if (allHit)
            {
                destroyedShips.Add(info);
                MarkCellsAroundShip(info, isMyField);
            }
        }

        private void MarkCellsAroundShip(ShipInfo info, bool isMyField)
        {
            for (int i = 0; i < info.Length; i++)
            {
                int cx = info.Horizontal ? info.StartX + i : info.StartX;
                int cy = info.Horizontal ? info.StartY : info.StartY + i;

                for (int dy = -1; dy <= 1; dy++)
                {
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;

                        if (nx >= 0 && nx < GameField.Size && ny >= 0 && ny < GameField.Size)
                        {
                            var cell = isMyField ? controller.PlayerField.GetCell(nx, ny) :
                                                   controller.OpponentField.GetCell(nx, ny);

                            if (cell == CellStatus.Empty)
                            {
                                if (isMyField)
                                {
                                    controller.PlayerField.RecordShotResult(nx, ny, false);
                                    myButtons[nx, ny].BackColor = Color.LightGray;
                                }
                                else
                                {
                                    controller.OpponentField.RecordShotResult(nx, ny, false);
                                    enemyButtons[nx, ny].BackColor = Color.LightGray;
                                }
                            }
                        }
                    }
                }
            }
        }

        //Инициализация оставшихся кораблей
        private void InitRemainingShips()
        {
            remainingShips = new Dictionary<int, int>
            {
                { 4, 1 },
                { 3, 2 },
                { 2, 3 },
                { 1, 4 }
            };
        }

        //Обновление UI выбора корабля
        private void UpdateShipSelectionUI()
        {
            try
            {
                _cmbShipSize.Items.Clear();
                foreach (var kv in remainingShips)
                {
                    int size = kv.Key;
                    int count = kv.Value;
                    _cmbShipSize.Items.Add($"{size}-клеточный (осталось {count})");
                }

                if (_cmbShipSize.Items.Count > 0)
                {
                    if (_cmbShipSize.SelectedIndex < 0)
                        _cmbShipSize.SelectedIndex = 0;
                    _cmbShipSize.Enabled = true;
                }
                else
                {
                    _cmbShipSize.Enabled = false;
                }
            }
            catch { }
        }

        //Получение выбранного размера корабля
        private int? GetSelectedShipSize()
        {
            try
            {
                if (_cmbShipSize.SelectedItem == null)
                    return null;

                string text = _cmbShipSize.SelectedItem.ToString();
                int dashIndex = text.IndexOf('-');
                if (dashIndex <= 0)
                    return null;

                string numStr = text.Substring(0, dashIndex);
                if (int.TryParse(numStr, out int size))
                    return size;

                return null;
            }
            catch
            {
                return null;
            }
        }

        // Подготовка поля для ручной расстановки
        private void PrepareEmptyBoardForManual()
        {
            controller.ResetState();
            lastShotPoint = null;
            shipCells.Clear();
            destroyedShips.Clear();
            ResetDraggingState();

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    myButtons[x, y].BackColor = Color.LightBlue;
                    myButtons[x, y].Enabled = true;
                }
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    enemyButtons[x, y].BackColor = Color.LightBlue;
                }
            }

            InitRemainingShips();
            manualSetupMode = true;

            UpdateShipSelectionUI();

            try
            {
                _cmbShipSize.Visible = true;
            }
            catch { }

            _lblStatus.Text = "Выберите размер корабля и кликните на поле.";
        }

        // Проверка IP 
        private bool IsValidIp(string ip)
        {
            if (string.IsNullOrWhiteSpace(ip))
                return false;

            ip = ip.Trim();

            if (ip.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                return true;

            return IPAddress.TryParse(ip, out _);
        }

        // Создание сетевого подключения 
        private void CreateNetwork(bool isHost, string ip, int port)
        {
            network = new NetworkController(isHost, ip, port);
            network.ConnectionEstablished += OnConnected;
            network.AttackReceived += OnShotReceived;
            network.ResultReceived += OnResultReceived;
            network.ResetReceived += OnResetReceived;
            network.ConnectionLost += OnDisconnected;
        }

        // Запуск сети в фоне 
        private void StartNetworkInBackground()
        {
            var net = network;
            var t = new Thread(() =>
            {
                try { net.EstablishConnection(); }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        // закрытие сети 
        private void SafeCloseNetwork()
        {
            var net = network;
            network = null;

            if (net == null)
                return;

            suppressNextDisconnectMessage = true;

            var t = new Thread(() =>
            {
                try { net.TerminateConnection(); }
                catch { }
            });
            t.IsBackground = true;
            t.Start();
        }

        //Обработка кнопок
        private void BtnHost_Click(object sender, EventArgs e)
        {
            if (state != AppState.Idle)
            {
                MessageBox.Show(
                    "Сейчас нельзя быть хостом. Завершите текущее соединение.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!controller.FleetPrepared)
            {
                var res = MessageBox.Show(
                    "Ваш флот не готов.\nРазместить корабли случайно?",
                    "Флот не готов",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    PrepareRandomFleet();
                }
                else
                {
                    MessageBox.Show(
                        "Завершите ручную расстановку флота перед началом игры.",
                        "Ручная расстановка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            isHost = true;
            controller.AssignRole(true);

            CreateNetwork(true, "", Port);
            SetState(AppState.WaitingForConnection, "Ожидание подключения клиента...");
            StartNetworkInBackground();
        }

        private void BtnJoin_Click(object sender, EventArgs e)
        {
            if (state != AppState.Idle)
            {
                MessageBox.Show(
                    "Сейчас нельзя присоединиться. Завершите текущее соединение.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!controller.PlayerField.FleetDeployed)
            {
                var res = MessageBox.Show(
                    "ГДЕ ФЛОТ?!",
                    "Флот не готов",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    PrepareRandomFleet();
                }
                else
                {
                    MessageBox.Show(
                        "КОРОБЛИ ДОСТАВЬ!!!!!!",
                        "Ручная расстановка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }
            }

            string ip = _txtIp.Text.Trim();

            if (ip.Equals("localhost", StringComparison.OrdinalIgnoreCase))
                ip = "127.0.0.1";

            if (!IsValidIp(ip))
            {
                MessageBox.Show(
                    "Введите корректный IP адрес (например: 192.168.1.10 или localhost).",
                    "Неверный IP",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                _txtIp.Focus();
                _txtIp.SelectAll();
                return;
            }

            isHost = false;
            controller.AssignRole(false);

            CreateNetwork(false, ip, Port);
            SetState(AppState.WaitingForConnection, $"Подключение к хосту {ip}...");
            StartNetworkInBackground();
        }

        private void _btnCancel_Click(object sender, EventArgs e)
        {
            if (state == AppState.Connected && controller.CurrentPhase == GamePhase.InProgress)
            {
                MessageBox.Show("Нельзя стирать корабли во время игры!", "Предупреждение",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show("Вы действительно хотите стереть все корабли?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                PrepareEmptyBoards();
                SetState(AppState.Idle, "Коробли сненсены");
            }
        }

        private void _btnEndGame_Click(object sender, EventArgs e)
        {
            if (state != AppState.Connected)
            {
                MessageBox.Show(
                    "Нет активного подключения для завершения.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show(
                "Завершить раунд и отключиться?",
                "Завершение раунда",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.No)
                return;

            SafeCloseNetwork();
            PrepareEmptyBoards();
            SetState(AppState.Idle, "НЕТ СОЕДИНЕНИЯ!!!!.");
        }

        private void _btnManualSetup_Click(object sender, EventArgs e)
        {
            if (state != AppState.Idle)
            {
                MessageBox.Show(
                    "Ручная расстановка возможна только перед началом соединения.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            PrepareEmptyBoardForManual();
        }

        //Сеть
        private void OnConnected()
        {
            Invoke((Action)(() =>
            {
                if (state != AppState.WaitingForConnection)
                    return;

                try
                {
                    controller.StartGame();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось начать раунд: " + ex.Message,
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                SetState(AppState.Connected,
                    isHost
                        ? "Подключено - Вы хост. Начинайте игру."
                        : " Подключено - Вы клиент. Ожидайте своего хода.");

                MessageBox.Show(
                    "Подключение успешно!\nДА НАЧНЁТСЯ БИТВА!!!!!!",
                    "Подключение готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }));
        }

        private void OnShotReceived(int x, int y)
        {
            Invoke((Action)(() =>
            {
                if (x < 0 || x >= GameField.Size || y < 0 || y >= GameField.Size)
                    return;

                if (state != AppState.Connected || controller.CurrentPhase != GamePhase.InProgress)
                    return;

                var result = controller.ProcessIncomingAttack(x, y);
                var status = result.status;
                bool isHit = result.hit;
                bool hasLost = result.lost;

                if (status == CellStatus.Hit)
                {
                    myButtons[x, y].BackColor = Color.Red;

                    CheckAndMarkDestroyedShip(x, y, true);
                }
                else if (status == CellStatus.Miss)
                    myButtons[x, y].BackColor = Color.LightGray;

                string msg = isHit ? "HIT" : "MISS";
                if (hasLost)
                    msg = "WIN";

                try { network?.TransmitResult(msg); } catch { }

                if (hasLost)
                {
                    ShowLoseScreen();
                }
            }));
        }

        private void OnResultReceived(string result)
        {
            Invoke((Action)(() =>
            {
                if (state != AppState.Connected || controller.CurrentPhase != GamePhase.InProgress)
                    return;

                if (!lastShotPoint.HasValue)
                    return;

                int x = lastShotPoint.Value.X;
                int y = lastShotPoint.Value.Y;

                if (x < 0 || x >= GameField.Size || y < 0 || y >= GameField.Size)
                    return;

                var r = controller.ProcessAttackResult(x, y, result);
                bool isHit = r.hit;
                bool enemyLost = r.opponentDefeated;

                if (isHit)
                {
                    enemyButtons[x, y].BackColor = Color.Red;

                    CheckAndMarkDestroyedShip(x, y, false);
                }
                else
                {
                    enemyButtons[x, y].BackColor = Color.LightGray;
                }

                if (enemyLost)
                {
                    ShowWinScreen();
                }
            }));
        }

        private void OnResetReceived()
        {
            Invoke((Action)(() =>
            {
                if (state != AppState.Connected)
                    return;

                RestartGame();
            }));
        }

        private void OnDisconnected()
        {
            Invoke((Action)(() =>
            {
                if (suppressNextDisconnectMessage)
                {
                    suppressNextDisconnectMessage = false;
                    return;
                }

                network = null;
                controller.ResetState();

                if (state == AppState.WaitingForConnection)
                {
                    MessageBox.Show(
                        "Не удалось подключиться к другому игроку.",
                        "Подключение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else if (state == AppState.Connected)
                {
                    MessageBox.Show(
                        "Соединение потеряно во время игры.",
                        "Подключение",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                if (this.WindowState == FormWindowState.Minimized)
                    this.WindowState = FormWindowState.Normal;

                this.Activate();
                this.BringToFront();

                PrepareEmptyBoards();
                SetState(AppState.Idle, " Нет соединения.");
            }));
        }

        // Показ экрана проигрыша
        private void ShowLoseScreen()
        {
            _panelEnemyBoard.Enabled = false;
            loseForm.ShowDialog();

            if (!loseForm.IsRestarting)
            {
                _panelEnemyBoard.Enabled = true;
            }
        }

        //Показ экрана победы
        private void ShowWinScreen()
        {
            _panelEnemyBoard.Enabled = false;
            winForm.ShowDialog();

            if (!winForm.IsRestarting)
            {
                _panelEnemyBoard.Enabled = true;
            }
        }

        // Перезапуск игры 
        private void OnRestartGame()
        {
            RestartGame();
        }

        private void RestartGame()
        {
            controller.ResetState();
            destroyedShips.Clear();
            ResetDraggingState();

            if (network != null && state == AppState.Connected)
            {
                network.TransmitReset();
            }

            for (int y = 0; y < GameField.Size; y++)
            {
                for (int x = 0; x < GameField.Size; x++)
                {
                    myButtons[x, y].BackColor = Color.LightBlue;
                    enemyButtons[x, y].BackColor = Color.LightBlue;
                }
            }

            PrepareRandomFleet();

            if (network != null)
            {
                controller.StartGame();
                SetState(AppState.Connected,
                    isHost
                        ? "Новая игра - Вы хост."
                        : " Новая игра - Вы клиент.");
            }
            else
            {
                SetState(AppState.Idle, "ФЛОТ ГОТОВ!!!!!!!");
            }

            _panelEnemyBoard.Enabled = true;
        }

        // Возврат в меню
        private void OnReturnToMenu()
        {
            SafeCloseNetwork();
            this.Hide();

            Form1 mainMenu = new Form1();
            mainMenu.FormClosed += (s, args) => this.Close();
            mainMenu.Show();
        }

        // Клик по моему полю (размещение нового корабля)
        private void MyBoardButton_Click(object sender, EventArgs e)
        {
            if (!manualSetupMode || isDragging)
                return;

            if (remainingShips == null || remainingShips.Count == 0)
                return;

            Button btn = sender as Button;
            if (btn == null)
                return;

            var p = (Point)btn.Tag;
            int x = p.X;
            int y = p.Y;

            int? sizeOpt = GetSelectedShipSize();
            if (!sizeOpt.HasValue)
            {
                MessageBox.Show(
                    "Выберите размер корабля из списка перед размещением.",
                    "Корабль не выбран",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int size = sizeOpt.Value;

            if (!remainingShips.ContainsKey(size) || remainingShips[size] <= 0)
            {
                MessageBox.Show(
                    "Не осталось кораблей этого размера.",
                    "Лимит кораблей",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                UpdateShipSelectionUI();
                return;
            }

            // Размещение кораблей горизонтально
            ShipInfo info = new ShipInfo
            {
                StartX = x,
                StartY = y,
                Length = size,
                Horizontal = true
            };

            bool placed = false;

            for (int attempt = 0; attempt < 4; attempt++)
            {
                switch (attempt)
                {
                    case 0:
                        info.StartX = x;
                        info.StartY = y;
                        info.Horizontal = true;
                        break;
                    case 1:
                        info.StartX = x;
                        info.StartY = y;
                        info.Horizontal = false;
                        break;
                    case 2:
                        info.StartX = x - size + 1;
                        info.StartY = y;
                        info.Horizontal = true;
                        break;
                    case 3:
                        info.StartX = x;
                        info.StartY = y - size + 1;
                        info.Horizontal = false;
                        break;
                }

                if (info.StartX >= 0 && info.StartY >= 0 &&
                    (!info.Horizontal || info.StartX + size <= GameField.Size) &&
                    (info.Horizontal || info.StartY + size <= GameField.Size))
                {
                    if (CanPlaceShipHere(info, null))
                    {
                        placed = PlaceShip(info);
                        if (placed) break;
                    }
                }
            }

            if (!placed)
            {
                MessageBox.Show(
                    "Нельзя разместить корабль здесь.",
                    "Неверная позиция",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            remainingShips[size]--;
            if (remainingShips[size] <= 0)
                remainingShips.Remove(size);

            UpdateShipSelectionUI();

            if (remainingShips.Count == 0)
            {
                manualSetupMode = false;

                foreach (var b in myButtons)
                    b.Enabled = false;

                controller.NotifyManualDeploymentComplete();

                if (state == AppState.Idle)
                {
                    MessageBox.Show(
                        "Все корабли размещены успешно.",
                        "Флот готов",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _lblStatus.Text = "Флот готов.";
                }
                else if (state == AppState.Connected && controller.CurrentPhase == GamePhase.FleetReady)
                {
                    try
                    {
                        controller.StartGame();

                        MessageBox.Show(
                            "Все корабли размещены успешно.",
                            "Флот готов",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        _lblStatus.Text = isHost
                            ? "Новый раунд - Вы хост."
                            : "Новый раунд - Вы клиент.";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Не удалось начать новый раунд: " + ex.Message,
                            "Ошибка",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
                else
                {
                    _lblStatus.Text = "Флот готов.";
                }
            }
            else
            {
                _lblStatus.Text = "Выберите размер корабля и кликните на поле.";
            }
        }

        // Клик по полю противника (выстрел)
        private void EnemyButton_Click(object sender, EventArgs e)
        {
            if (state != AppState.Connected || controller.CurrentPhase != GamePhase.InProgress)
            {
                MessageBox.Show(
                    "Нет активного раунда в данный момент.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!controller.IsPlayerTurn)
            {
                MessageBox.Show(
                    "Сейчас не ваш ход.",
                    "Информация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var btn = sender as Button;
            if (btn == null) return;

            var p = (Point)btn.Tag;
            int x = p.X;
            int y = p.Y;

            if (x < 0 || x >= GameField.Size || y < 0 || y >= GameField.Size)
                return;

            var cell = controller.OpponentField.GetCell(x, y);
            if (cell == CellStatus.Hit || cell == CellStatus.Miss)
            {
                MessageBox.Show(
                    "Эта клетка уже атакована.",
                    "Предупреждение",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            lastShotPoint = p;

            try
            {
                network?.TransmitAttack(x, y);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка при отправке выстрела: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void GameForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (network != null)
            {
                if (state == AppState.Connected && controller.CurrentPhase == GamePhase.InProgress)
                {
                    var res = MessageBox.Show(
                        "Вы подключены и игра не окончена.\nВы уверены, что хотите выйти?",
                        "Подтверждение выхода",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (res == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }
                else if (state == AppState.WaitingForConnection)
                {
                    var res = MessageBox.Show(
                        "Подключение в процессе.\nЗакрытие сейчас отменит его.\nПродолжить?",
                        "Подтверждение выхода",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (res == DialogResult.No)
                    {
                        e.Cancel = true;
                        return;
                    }
                }

                SafeCloseNetwork();
            }
        }

        private void _panelMyBoard_Paint(object sender, PaintEventArgs e)
        {
        }

        private void GameForm_Load(object sender, EventArgs e)
        {
        }

        private void _txtIp_TextChanged(object sender, EventArgs e)
        {
        }
    }
}