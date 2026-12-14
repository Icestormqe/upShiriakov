using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using уп.Admin;
using уп.New;

namespace уп
{
    public partial class Меню_Администратора : Form
    {
        public Меню_Администратора()
        {
            InitializeComponent();
        }

        private void Меню_Администратора_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Пользователи polz = new Пользователи();
            this.Visible = false;
            polz.ShowDialog();
            this.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Категория cat = new Категория();
            this.Visible = false;
            cat.ShowDialog();
            this.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Импорт_экспорт import = new Импорт_экспорт();
            this.Visible = false;
            import.ShowDialog();
            this.Visible = true;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 fr = new Form1();
            this.Visible = false;
            fr.ShowDialog();
            this.Visible = true;
            //this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Настройки nas = new Настройки();
            this.Visible = false;
            nas.ShowDialog();
            this.Visible = true;
        }
    }
}
