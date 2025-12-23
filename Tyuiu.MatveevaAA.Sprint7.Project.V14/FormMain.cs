using System.Drawing.Text;
using System.Media;
using Tyuiu.MatveevaAA.Sprint7.Project.V14.Lib;
using Tyuiu.MatveevaAA.Sprint7.Project.V14.Properties;


namespace Tyuiu.MatveevaAA.Sprint7.Project.V14
{
    public partial class FormMain : Form
    {

        DataService ds = new DataService();
        private SoundPlayer soundMusic;
        private SoundPlayer soundMagic;

        public FormMain()
        {
            InitializeComponent();
            soundMagic = new SoundPlayer(Properties.Resources.новигод);
            soundMagic.Load();



        }
        private void button_Marshrut1_MAA_Click(object sender, EventArgs e)
        {
            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();


            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut1 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut2_MAA_Click(object sender, EventArgs e)
        {

            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();

            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut2 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut3_MAA_Click(object sender, EventArgs e)
        {

            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();


            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut3 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut4_MAA_Click(object sender, EventArgs e)
        {

            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();


            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut4 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut5_MAA_Click(object sender, EventArgs e)
        {

            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();

            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut5 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut6_MAA_Click_1(object sender, EventArgs e)
        {

            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();


            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut6 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut7_MAA_Click(object sender, EventArgs e)
        {


            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();


            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut7 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button_Marshrut8_MAA_Click(object sender, EventArgs e)
        {


            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();

            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormMarshrut8 M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            List<Control> controlsOnPanel = new List<Control>();
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                controlsOnPanel.Add(control);
            }
            for (int tag = 0; tag < 8; tag++)
            {
                Control control = controlsOnPanel.FirstOrDefault(c =>
                c.Tag != null && c.Tag.ToString() == tag.ToString());
                control.Enabled = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Control> controlsOnPanel = new List<Control>();
            foreach (Control control in tableLayoutPanel1.Controls)
            {
                controlsOnPanel.Add(control);
            }
            for (int tag = 0; tag < 8; tag++)
            {
                Control control = controlsOnPanel.FirstOrDefault(c =>
                c.Tag != null && c.Tag.ToString() == tag.ToString());
                control.Enabled = false;
                string word = richTextBox1.Text;
                List<int> arrNumbs = ds.FindWord(word);
                for (int i = 0; i < arrNumbs.Count; i++)

                    if (arrNumbs[i] == tag) { control.Enabled = true; }
            }
        }


        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (soundMagic == null)
            {
                soundMagic = new SoundPlayer(Properties.Resources.новигод);
            }

            soundMagic.PlayLooping();

            Panel Panel = new Panel();
            Panel.BackColor = Color.MintCream;
            Panel.Dock = DockStyle.Fill;
            this.Controls.Add(Panel);
            Panel.BringToFront();

            FormInfo M = new();
            M.Owner = this;

            M.FormClosed += (s, args) =>
            {
                this.Controls.Remove(Panel);
                Panel.Dispose();
            };
            M.ShowDialog();

        }   
    }
}