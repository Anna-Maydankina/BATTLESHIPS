using System;
using System.Windows.Forms;

namespace BATTLESHIPS
{
    public partial class Form3 : Form
    {
        public event Action RestartRequested;
        public event Action ReturnToMenuRequested;
        public bool IsRestarting { get; private set; }

        public Form3()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Победа!";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Можно добавить красивый фон или иконку
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Кнопка "Играть снова"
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

        private void Form3_Load(object sender, EventArgs e)
        {

        }
    }
}