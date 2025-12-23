using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tyuiu.MatveevaAA.Sprint7.Project.V14.Lib;

namespace Tyuiu.MatveevaAA.Sprint7.Project.V14
{
    public partial class FormMarshrut1 : Form
    {
        DataService ds = new DataService();
        public FormMarshrut1()
        {
            InitializeComponent();
            int numb = 0;
            label_InfoMrshrt1_MAA.Text = ds.InfoOneMrshrts(ds.Ostanovki(@"C:\Users\антон\source\repos\Tyuiu.MatveevaAA.Sprint7\Остановки.txt"), ds.AllMarshrutInfo(@"C:\Users\антон\source\repos\Tyuiu.MatveevaAA.Sprint7\Маршруты.txt"), numb);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
