using FormsTZ;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace уп
{
    public partial class Форма_настроек : Form
    {
        public Форма_настроек()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
        }

        private void Форма_настроек_Load(object sender, EventArgs e)
        {
            textBox1.Text = UserConfigs.Get("host");
            textBox2.Text = UserConfigs.Get("database");
            textBox3.Text = UserConfigs.Get("uid");
            textBox4.Text = UserConfigs.Get("pwd");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text) ||
               string.IsNullOrWhiteSpace(textBox3.Text) ||
               string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                UserConfigs.Set(
                    textBox1.Text,
                    textBox2.Text,
                    textBox3.Text,
                    textBox4.Text
                );

                MessageBox.Show("Настройки подключения успешно сохранены!", "Сохранить", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Application.Restart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения настроек: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
