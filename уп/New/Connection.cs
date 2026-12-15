using FormsTZ;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace уп.New
{
    public static class Connection
    {
        public static string connection =
            $"Server={UserConfigs.Get("host")};" +
            $"User={UserConfigs.Get("uid")};" +
            $"Password={UserConfigs.Get("pwd")};" +
            $"Database={UserConfigs.Get("database")};" +
            $"Port=3306;";

        public static void TryToConnect()
        {
            MySqlConnection con = new MySqlConnection(connection);

            try
            {
                con.Open();
                con.Close();
            }
            catch (MySqlException ex) when (ex.Number == 1049)
            {
                bool restored = Backup.OfferRestoreMissingDatabase();

                if (!restored)
                {
                    Environment.Exit(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к серверу.\n{ex.Message}", "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult res = MessageBox.Show("Настроить подключение?", "ОШИБКА", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    Форма_настроек formConfig = new Форма_настроек();
                    formConfig.ShowDialog();
                }
            }
        }
    }
}
