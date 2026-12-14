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

namespace уп.Admin
{
    public partial class Настройки : Form
    {
        public Настройки()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            int newSeconds = (int)numericUpDown1.Value;
            InactivityManager.SetTimeoutSeconds(newSeconds);

            MessageBox.Show($"Время бездействия обновлено: {newSeconds} сек.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void Настройки_Load(object sender, EventArgs e)
        {
            numericUpDown1.Value = InactivityManager.GetTimeoutSeconds();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
