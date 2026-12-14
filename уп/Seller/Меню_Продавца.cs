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
    public partial class Меню_Продавца : Form
    {
        public Меню_Продавца()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Просмотр_товаров slook = new Просмотр_товаров();
            this.Visible = false;
            slook.ShowDialog();
            this.Visible = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Клиенты client = new Клиенты();
            this.Visible = false;
            client.ShowDialog();
            this.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Новый_заказ new_1 = new Новый_заказ();
            this.Visible = false;
            new_1.ShowDialog();
            this.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Учет_заказов_просмотр_продавец uch = new Учет_заказов_просмотр_продавец();
            this.Visible = false;
            uch.ShowDialog();
            this.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 fr = new Form1();
            this.Visible = false;
            fr.ShowDialog();
            this.Visible = true; ;
        }

        private void Меню_Продавца_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;
        }
    }
}
