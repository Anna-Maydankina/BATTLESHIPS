using System;
using System.Windows.Forms;

namespace BATTLESHIPS
{
    public partial class Form2 : Form
    {
        public event Action RestartRequested;
        public event Action ReturnToMenuRequested;
        public bool IsRestarting { get; private set; }

        public Form2()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Поражение";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsRestarting = true;
            RestartRequested?.Invoke();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Кнопка "В главное меню"
            IsRestarting = false;
            ReturnToMenuRequested?.Invoke();
            this.Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}