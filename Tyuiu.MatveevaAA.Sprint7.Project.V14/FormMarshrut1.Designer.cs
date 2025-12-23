using Tyuiu.MatveevaAA.Sprint7.Project.V14.Lib;
namespace Tyuiu.MatveevaAA.Sprint7.Project.V14
{
    partial class FormMarshrut1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMarshrut1));
            label_InfoMrshrt1_MAA = new Label();
            groupBox1 = new GroupBox();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label_InfoMrshrt1_MAA
            // 
            label_InfoMrshrt1_MAA.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label_InfoMrshrt1_MAA.ImageAlign = ContentAlignment.MiddleLeft;
            label_InfoMrshrt1_MAA.Location = new Point(3, 133);
            label_InfoMrshrt1_MAA.Name = "label_InfoMrshrt1_MAA";
            label_InfoMrshrt1_MAA.Size = new Size(1140, 394);
            label_InfoMrshrt1_MAA.TabIndex = 0;
            label_InfoMrshrt1_MAA.Text = "label";
            label_InfoMrshrt1_MAA.TextAlign = ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.BackColor = Color.White;
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Controls.Add(label_InfoMrshrt1_MAA);
            groupBox1.Font = new Font("Sitka Heading", 16.1999989F, FontStyle.Regular, GraphicsUnit.Point, 204);
            groupBox1.Location = new Point(0, -12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1146, 542);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.BackgroundImage = (Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            pictureBox1.Location = new Point(1034, 22);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(112, 108);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // FormMarshrut1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1146, 534);
            Controls.Add(groupBox1);
            Name = "FormMarshrut1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormMarshrut1";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label_InfoMrshrt1_MAA;
        private GroupBox groupBox1;
        private PictureBox pictureBox1;
    }
}