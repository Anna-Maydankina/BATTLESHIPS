namespace BATTLESHIPS
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox _txtIp;
        private Button _btnHost;
        private Button _btnJoin;
        private Label _lblStatus;
        private Panel _panelMyBoard;
        private Panel _panelEnemyBoard;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GameForm));
            _txtIp = new TextBox();
            _btnHost = new Button();
            _btnJoin = new Button();
            _lblStatus = new Label();
            _panelMyBoard = new Panel();
            _panelEnemyBoard = new Panel();
            _btnEndGame = new Button();
            _btnCancel = new Button();
            _lblMyIp = new Label();
            _btnManualSetup = new Button();
            _cmbShipSize = new ComboBox();
            SuspendLayout();
            // 
            // _txtIp
            // 
            _txtIp.Location = new Point(165, 44);
            _txtIp.Margin = new Padding(4, 5, 4, 5);
            _txtIp.Name = "_txtIp";
            _txtIp.Size = new Size(199, 27);
            _txtIp.TabIndex = 0;
            _txtIp.TextChanged += _txtIp_TextChanged;
            // 
            // _btnHost
            // 
            _btnHost.BackColor = Color.LightPink;
            _btnHost.Location = new Point(13, 12);
            _btnHost.Margin = new Padding(4, 5, 4, 5);
            _btnHost.Name = "_btnHost";
            _btnHost.Size = new Size(144, 27);
            _btnHost.TabIndex = 1;
            _btnHost.Text = "Создать комнату";
            _btnHost.UseVisualStyleBackColor = false;
            _btnHost.Click += BtnHost_Click;
            // 
            // _btnJoin
            // 
            _btnJoin.BackColor = Color.LightPink;
            _btnJoin.Location = new Point(13, 44);
            _btnJoin.Margin = new Padding(4, 5, 4, 5);
            _btnJoin.Name = "_btnJoin";
            _btnJoin.Size = new Size(144, 27);
            _btnJoin.TabIndex = 2;
            _btnJoin.Text = "Присоединиться";
            _btnJoin.UseVisualStyleBackColor = false;
            _btnJoin.Click += BtnJoin_Click;
            // 
            // _lblStatus
            // 
            _lblStatus.AutoSize = true;
            _lblStatus.Location = new Point(13, 85);
            _lblStatus.Margin = new Padding(4, 0, 4, 0);
            _lblStatus.Name = "_lblStatus";
            _lblStatus.Size = new Size(81, 20);
            _lblStatus.TabIndex = 3;
            _lblStatus.Text = "текст текст";
            // 
            // _panelMyBoard
            // 
            _panelMyBoard.BackColor = Color.LightPink;
            _panelMyBoard.Location = new Point(556, 12);
            _panelMyBoard.Margin = new Padding(4, 5, 4, 5);
            _panelMyBoard.Name = "_panelMyBoard";
            _panelMyBoard.Size = new Size(308, 360);
            _panelMyBoard.TabIndex = 4;
            _panelMyBoard.Paint += _panelMyBoard_Paint;
            // 
            // _panelEnemyBoard
            // 
            _panelEnemyBoard.BackColor = Color.LightPink;
            _panelEnemyBoard.Location = new Point(872, 12);
            _panelEnemyBoard.Margin = new Padding(4, 5, 4, 5);
            _panelEnemyBoard.Name = "_panelEnemyBoard";
            _panelEnemyBoard.Size = new Size(308, 360);
            _panelEnemyBoard.TabIndex = 5;
            // 
            // _btnEndGame
            // 
            _btnEndGame.BackColor = Color.LightPink;
            _btnEndGame.Location = new Point(455, 12);
            _btnEndGame.Margin = new Padding(4, 5, 4, 5);
            _btnEndGame.Name = "_btnEndGame";
            _btnEndGame.Size = new Size(83, 39);
            _btnEndGame.TabIndex = 6;
            _btnEndGame.Text = "Сдаться";
            _btnEndGame.UseVisualStyleBackColor = false;
            _btnEndGame.Click += _btnEndGame_Click;
            // 
            // _btnCancel
            // 
            _btnCancel.BackColor = Color.LightPink;
            _btnCancel.Location = new Point(13, 148);
            _btnCancel.Margin = new Padding(4, 5, 4, 5);
            _btnCancel.Name = "_btnCancel";
            _btnCancel.Size = new Size(144, 35);
            _btnCancel.TabIndex = 7;
            _btnCancel.Text = "Стереть";
            _btnCancel.UseVisualStyleBackColor = false;
            _btnCancel.Click += _btnCancel_Click;
            // 
            // _lblMyIp
            // 
            _lblMyIp.AutoSize = true;
            _lblMyIp.Location = new Point(165, 15);
            _lblMyIp.Margin = new Padding(4, 0, 4, 0);
            _lblMyIp.Name = "_lblMyIp";
            _lblMyIp.Size = new Size(76, 20);
            _lblMyIp.TabIndex = 8;
            _lblMyIp.Text = "ваш айпи";
            // 
            // _btnManualSetup
            // 
            _btnManualSetup.BackColor = Color.LightPink;
            _btnManualSetup.Location = new Point(165, 148);
            _btnManualSetup.Margin = new Padding(4, 5, 4, 5);
            _btnManualSetup.Name = "_btnManualSetup";
            _btnManualSetup.Size = new Size(168, 35);
            _btnManualSetup.TabIndex = 9;
            _btnManualSetup.Text = "Расставить корабли";
            _btnManualSetup.UseVisualStyleBackColor = false;
            _btnManualSetup.Click += _btnManualSetup_Click;
            // 
            // _cmbShipSize
            // 
            _cmbShipSize.BackColor = Color.Pink;
            _cmbShipSize.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbShipSize.Enabled = false;
            _cmbShipSize.FormattingEnabled = true;
            _cmbShipSize.Location = new Point(341, 148);
            _cmbShipSize.Margin = new Padding(4, 5, 4, 5);
            _cmbShipSize.Name = "_cmbShipSize";
            _cmbShipSize.Size = new Size(160, 28);
            _cmbShipSize.TabIndex = 10;
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LavenderBlush;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1281, 515);
            Controls.Add(_cmbShipSize);
            Controls.Add(_btnManualSetup);
            Controls.Add(_lblMyIp);
            Controls.Add(_btnCancel);
            Controls.Add(_btnEndGame);
            Controls.Add(_panelEnemyBoard);
            Controls.Add(_panelMyBoard);
            Controls.Add(_lblStatus);
            Controls.Add(_btnJoin);
            Controls.Add(_btnHost);
            Controls.Add(_txtIp);
            Margin = new Padding(4, 5, 4, 5);
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Морской бой - OOP Version";
            Load += GameForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button _btnEndGame;
        private Button _btnCancel;
        private Label _lblMyIp;
        private Button _btnManualSetup;
        private ComboBox _cmbShipSize;
    }
}