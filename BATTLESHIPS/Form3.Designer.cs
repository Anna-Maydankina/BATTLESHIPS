namespace BATTLESHIPS
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form3));
            label1 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Book Antiqua", 18F, FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(146, 45);
            label1.Name = "label1";
            label1.Size = new Size(463, 36);
            label1.TabIndex = 0;
            label1.Text = "ВЫ СМОГЛИ ПРОДЕРЖАТЬСЯ!";
            // 
            // button1
            // 
            button1.Font = new Font("Book Antiqua", 12F, FontStyle.Italic, GraphicsUnit.Point, 204);
            button1.Location = new Point(254, 537);
            button1.Name = "button1";
            button1.Size = new Size(284, 83);
            button1.TabIndex = 1;
            button1.Text = "ЗАГНОБИТЬ ПРОИТИВНИКА СНОВА";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(750, 660);
            Controls.Add(button1);
            Controls.Add(label1);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button button1;
    }
}