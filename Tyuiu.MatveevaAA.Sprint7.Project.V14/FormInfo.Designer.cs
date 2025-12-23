namespace Tyuiu.MatveevaAA.Sprint7.Project.V14
{
    partial class FormInfo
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
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            richTextBox1 = new RichTextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.BackgroundImage = Properties.Resources.попопо;
            groupBox1.BackgroundImageLayout = ImageLayout.Stretch;
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(richTextBox1);
            groupBox1.Location = new Point(49, 56);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(811, 426);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = Properties.Resources._6e111f7f_0798_4f87_9cb3_a6c43a3000a9;
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(535, 67);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(227, 299);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.BackColor = Color.FromArgb(255, 224, 192);
            richTextBox1.Font = new Font("Sitka Subheading", 16.15F, FontStyle.Bold, GraphicsUnit.Point, 204);
            richTextBox1.Location = new Point(44, 67);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(436, 165);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "Программа разработана в рамках изучения языка #C Матвеевой Анастасией ПКТБ-25-1 ТИУ 2025Г";
            // 
            // FormInfo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(928, 515);
            Controls.Add(groupBox1);
            Name = "FormInfo";
            Text = "FormInfo";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private RichTextBox richTextBox1;
        private PictureBox pictureBox1;
    }
}