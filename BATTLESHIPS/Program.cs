using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;
using System.ComponentModel;

namespace BATTLESHIPS
{
    // перечисление состояний клетки
    public enum CellStatus
    {
        Empty,
        Ship,
        Hit,
        Miss
    }

    // перечисление фаз игры
    public enum GamePhase
    {
        NotStarted,
        FleetReady,
        InProgress,
        Finished
    }

    // перечисление состояний приложения
    public enum AppState
    {
        Idle,
        WaitingForConnection,
        Connected
    }

    // перечисление выбора реигра
    public enum ReplayChoice
    {
        None,
        Yes,
        No
    }

    // основной класс программы
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }

    // класс игрового поля
    public class GameField
    {
        public const int Size = 10;
        public static readonly int[] ShipSizes = { 4, 3, 3, 2, 2, 2, 1, 1, 1, 1 };
        public static readonly int TotalShipCells = ShipSizes.Sum();

        private readonly CellStatus[,] cells = new CellStatus[Size, Size];
        private readonly Random randomGen = new Random();
        public int AliveShipCells { get; private set; }
        public bool FleetDeployed => AliveShipCells == TotalShipCells;

        public CellStatus GetCell(int x, int y)
        {
            if (x < 0 || x >= Size || y < 0 || y >= Size)
                return CellStatus.Empty;
            return cells[x, y];
        }

        public void ClearAll()
        {
            Array.Clear(cells, 0, cells.Length);
            AliveShipCells = 0;
        }

        // Метод для очистки конкретной клетки (добавлен)
        public void ClearCell(int x, int y)
        {
            if (x < 0 || x >= Size || y < 0 || y >= Size)
                return;

            if (cells[x, y] == CellStatus.Ship)
                AliveShipCells--;

            cells[x, y] = CellStatus.Empty;
        }

        // размещение всех кораблей случайным образом
        public void DeployRandomFleet()
        {
            ClearAll();

            foreach (int shipLength in ShipSizes)
            {
                bool placedSuccessfully = false;
                int attempts = 0;
                while (!placedSuccessfully && attempts < 100)
                {
                    bool horizontal = randomGen.Next(2) == 0;
                    int startX = randomGen.Next(Size);
                    int startY = randomGen.Next(Size);

                    if (TryDeployShip(startX, startY, shipLength, horizontal))
                        placedSuccessfully = true;
                    attempts++;
                }
            }
        }

        // попытка разместить один корабль
        public bool TryDeployShip(int x, int y, int length, bool horizontal)
        {
            if (horizontal)
            {
                if (x < 0 || x + length > Size || y < 0 || y >= Size)
                    return false;
            }
            else
            {
                if (y < 0 || y + length > Size || x < 0 || x >= Size)
                    return false;
            }

            if (!CanDeployHere(x, y, length, horizontal))
                return false;

            for (int i = 0; i < length; i++)
            {
                int currentX = horizontal ? x + i : x;
                int currentY = horizontal ? y : y + i;
                cells[currentX, currentY] = CellStatus.Ship;
            }

            AliveShipCells += length;
            return true;
        }

        // проверка возможности размещения корабля
        private bool CanDeployHere(int x, int y, int length, bool horizontal)
        {
            for (int i = 0; i < length; i++)
            {
                int cx = horizontal ? x + i : x;
                int cy = horizontal ? y : y + i;

                for (int dy = cy - 1; dy <= cy + 1; dy++)
                {
                    for (int dx = cx - 1; dx <= cx + 1; dx++)
                    {
                        if (dx < 0 || dy < 0 || dx >= Size || dy >= Size)
                            continue;

                        if (cells[dx, dy] == CellStatus.Ship)
                            return false;
                    }
                }
            }
            return true;
        }

        // обработка выстрела по этому полю
        public CellStatus ProcessAttack(int x, int y, out bool hit, out bool defeated)
        {
            hit = false;
            defeated = false;

            if (x < 0 || x >= Size || y < 0 || y >= Size)
                return CellStatus.Empty;

            if (cells[x, y] == CellStatus.Ship)
            {
                cells[x, y] = CellStatus.Hit;
                hit = true;
                AliveShipCells--;
                if (AliveShipCells == 0) defeated = true;
            }
            else if (cells[x, y] == CellStatus.Empty)
            {
                cells[x, y] = CellStatus.Miss;
            }

            return cells[x, y];
        }

        // отметка результата выстрела по вражескому полю
        public void RecordShotResult(int x, int y, bool hit)
        {
            if (x < 0 || x >= Size || y < 0 || y >= Size)
                return;

            if (hit)
                cells[x, y] = CellStatus.Hit;
            else if (cells[x, y] == CellStatus.Empty)
                cells[x, y] = CellStatus.Miss;
        }
    }

    // класс управления игровой сессией
    public class BattleController
    {
        public GameField PlayerField { get; }
        public GameField OpponentField { get; }
        public bool IsHost { get; private set; }
        public bool IsPlayerTurn { get; private set; }
        public GamePhase CurrentPhase { get; private set; }
        public int SuccessfulHits { get; private set; }
        public bool FleetPrepared { get; private set; }

        public BattleController()
        {
            PlayerField = new GameField();
            OpponentField = new GameField();
            ResetState();
        }

        public void AssignRole(bool host)
        {
            IsHost = host;
            IsPlayerTurn = host;
        }

        public void ResetState()
        {
            PlayerField.ClearAll();
            OpponentField.ClearAll();
            SuccessfulHits = 0;
            CurrentPhase = GamePhase.NotStarted;
            IsPlayerTurn = false;
            FleetPrepared = false;
        }

        // подготовка случайного флота для игрока
        public void PrepareRandomFleet()
        {
            PlayerField.DeployRandomFleet();
            OpponentField.ClearAll();
            SuccessfulHits = 0;
            CurrentPhase = GamePhase.FleetReady;
            FleetPrepared = true;
        }

        public void NotifyManualDeploymentComplete()
        {
            OpponentField.ClearAll();
            SuccessfulHits = 0;
            CurrentPhase = GamePhase.FleetReady;
            FleetPrepared = true;
        }

        public void StartGame()
        {
            if (!FleetPrepared)
                throw new InvalidOperationException("флот не подготовлен");

            CurrentPhase = GamePhase.InProgress;
        }

        // обработка выстрела противника
        public (CellStatus status, bool hit, bool lost) ProcessIncomingAttack(int x, int y)
        {
            bool hit;
            bool lost;
            var status = PlayerField.ProcessAttack(x, y, out hit, out lost);

            if (!hit && !lost)
                IsPlayerTurn = true; // промах - ход переходит нам

            if (lost)
                CurrentPhase = GamePhase.Finished;

            return (status, hit, lost);
        }

        // обработка результата нашего выстрела
        public (bool hit, bool opponentDefeated) ProcessAttackResult(int x, int y, string result)
        {
            bool hit = (result == "HIT" || result == "WIN");
            bool opponentDefeated = false;

            OpponentField.RecordShotResult(x, y, hit);

            if (hit)
            {
                SuccessfulHits++;

                if (SuccessfulHits >= GameField.TotalShipCells)
                {
                    opponentDefeated = true;
                    CurrentPhase = GamePhase.Finished;
                }
            }

            if (result == "WIN")
            {
                opponentDefeated = true;
                CurrentPhase = GamePhase.Finished;
            }

            if (!hit && !opponentDefeated)
            {
                IsPlayerTurn = false;
            }

            return (hit, opponentDefeated);
        }

        // начало новой игры
        public void InitializeNewRound(bool randomDeployment)
        {
            OpponentField.ClearAll();
            SuccessfulHits = 0;

            if (randomDeployment)
            {
                PlayerField.DeployRandomFleet();
                FleetPrepared = true;
            }
            else
            {
                PlayerField.ClearAll();
                FleetPrepared = false;
            }

            CurrentPhase = GamePhase.FleetReady;
        }
    }

    // класс сетевого взаимодействия
    public class NetworkController
    {
        private readonly bool hostMode;
        private readonly string targetAddress;
        private readonly int targetPort;

        private TcpListener serverSocket;
        private TcpClient clientSocket;
        private NetworkStream dataStream;
        private StreamReader streamReader;
        private StreamWriter streamWriter;

        private Thread receiveThread;
        private CancellationTokenSource cancellationSource;
        private readonly object syncLock = new object();
        private bool disconnectFlag;

        public event Action ConnectionEstablished;
        public event Action<int, int> AttackReceived;
        public event Action<string> ResultReceived;
        public event Action ResetReceived;
        public event Action ConnectionLost;

        public NetworkController(bool isHost, string ipAddress, int port)
        {
            hostMode = isHost;
            targetAddress = ipAddress;
            targetPort = port;
        }

        // запуск сетевого соединения
        public void EstablishConnection()
        {
            cancellationSource = new CancellationTokenSource();

            if (hostMode)
                InitializeServer();
            else
                ConnectAsClient();
        }

        private void InitializeServer()
        {
            try
            {
                serverSocket = new TcpListener(IPAddress.Any, targetPort);
                serverSocket.Start();

                clientSocket = serverSocket.AcceptTcpClient();
                InitializeStreams();
                TriggerConnectionEstablished();
                BeginReceiving();
            }
            catch
            {
                CleanupResources();
                TriggerConnectionLost();
            }
        }

        private void ConnectAsClient()
        {
            try
            {
                clientSocket = new TcpClient();
                clientSocket.Connect(targetAddress, targetPort);

                InitializeStreams();
                TriggerConnectionEstablished();
                BeginReceiving();
            }
            catch
            {
                CleanupResources();
                TriggerConnectionLost();
            }
        }

        private void InitializeStreams()
        {
            dataStream = clientSocket.GetStream();
            streamReader = new StreamReader(dataStream);
            streamWriter = new StreamWriter(dataStream) { AutoFlush = true };
        }

        private void BeginReceiving()
        {
            receiveThread = new Thread(ReceiveMessages)
            {
                IsBackground = true
            };
            receiveThread.Start();
        }

        private void ReceiveMessages()
        {
            var token = cancellationSource.Token;

            try
            {
                while (!token.IsCancellationRequested)
                {
                    string message;
                    try
                    {
                        message = streamReader.ReadLine();
                    }
                    catch
                    {
                        break;
                    }

                    if (message == null)
                        break;

                    ProcessMessage(message);
                }
            }
            finally
            {
                CleanupResources();
                TriggerConnectionLost();
            }
        }

        private void ProcessMessage(string message)
        {
            if (message.StartsWith("SHOT:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = message.Split(':');
                if (parts.Length == 3 &&
                    int.TryParse(parts[1], out int x) &&
                    int.TryParse(parts[2], out int y))
                {
                    AttackReceived?.Invoke(x, y);
                }
            }
            else if (message.StartsWith("RESULT:", StringComparison.OrdinalIgnoreCase))
            {
                var result = message.Substring("RESULT:".Length).Trim();
                ResultReceived?.Invoke(result);
            }
            else if (message.Equals("RESET", StringComparison.OrdinalIgnoreCase))
            {
                ResetReceived?.Invoke();
            }
            else if (message.Equals("CLOSE", StringComparison.OrdinalIgnoreCase))
            {
                cancellationSource.Cancel();
            }
        }

        public void TransmitAttack(int x, int y)
        {
            lock (syncLock)
            {
                if (streamWriter == null) return;
                try
                {
                    streamWriter.WriteLine($"SHOT:{x}:{y}");
                }
                catch
                {
                    // ошибка отправки
                }
            }
        }

        public void TransmitResult(string result)
        {
            lock (syncLock)
            {
                if (streamWriter == null) return;
                try
                {
                    streamWriter.WriteLine($"RESULT:{result}");
                }
                catch
                {
                    // ошибка отправки
                }
            }
        }

        public void TransmitReset()
        {
            lock (syncLock)
            {
                if (streamWriter == null) return;
                try
                {
                    streamWriter.WriteLine("RESET");
                }
                catch
                {
                    // ошибка отправки
                }
            }
        }

        public void TerminateConnection()
        {
            lock (syncLock)
            {
                if (cancellationSource == null)
                    return;

                try
                {
                    streamWriter?.WriteLine("CLOSE");
                }
                catch { }

                try
                {
                    cancellationSource.Cancel();
                }
                catch { }

                CleanupResources();
            }
        }

        private void CleanupResources()
        {
            lock (syncLock)
            {
                try { streamReader?.Dispose(); } catch { }
                try { streamWriter?.Dispose(); } catch { }
                try { dataStream?.Close(); } catch { }
                try { clientSocket?.Close(); } catch { }
                try { serverSocket?.Stop(); } catch { }

                streamReader = null;
                streamWriter = null;
                dataStream = null;
                clientSocket = null;
                serverSocket = null;
            }
        }

        private void TriggerConnectionEstablished()
        {
            try { ConnectionEstablished?.Invoke(); } catch { }
        }

        private void TriggerConnectionLost()
        {
            lock (syncLock)
            {
                if (disconnectFlag)
                    return;

                disconnectFlag = true;
            }

            try { ConnectionLost?.Invoke(); } catch { }
        }
    }
}