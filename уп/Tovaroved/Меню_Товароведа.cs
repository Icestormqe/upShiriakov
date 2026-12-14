using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using уп.New;

namespace уп
{
    public partial class Меню_Товароведа : Form
    {
        public Меню_Товароведа()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Спортивные_добавки spd = new Спортивные_добавки();
            this.Visible = false;
            spd.ShowDialog();
            this.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Учёт_заказов uch_Z = new Учёт_заказов();
            this.Visible = false;
            uch_Z.ShowDialog();
            this.Visible = true;

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 fr = new Form1();
            this.Visible = false;
            fr.ShowDialog();
            this.Visible = true;
        }

        private void Меню_Товараведа_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO; 
        }
    }
}
