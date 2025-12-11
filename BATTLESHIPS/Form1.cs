using System;
using System.Windows.Forms;

namespace BATTLESHIPS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            BATTLESHIPS.GameForm gameForm = new BATTLESHIPS.GameForm();

          
            this.Hide();

            gameForm.FormClosed += (s, args) =>
            {
                this.Show();
            };

            gameForm.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}