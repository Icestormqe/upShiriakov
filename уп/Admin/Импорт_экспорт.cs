using FormsTZ;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using уп.New;

namespace уп
{
    public partial class Импорт_экспорт : Form
    {
        public Импорт_экспорт()
        {
            InitializeComponent();
        }
        string selectedForImport;
        string selectedForExport;
        string pathToFile;
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void Импорт_экспорт_Load(object sender, EventArgs e)
        {
            string database = ConfigurationManager.AppSettings["database"];
            Execution.FillComboBox("SHOW TABLES", $"Tables_in_{database}", Connection.connection, comboBox1);
            Execution.FillComboBox("SHOW TABLES", $"Tables_in_{database}", Connection.connection, comboBox2);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedForImport = comboBox1.SelectedItem.ToString();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedForExport = comboBox2.SelectedItem.ToString();
        }

        static public string ImportFromCSV(string tableName, string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

            char[] candidates = { ',', ';', '\t', '|' };
            char spliter = ',';
            int bestCount = 0;

            foreach (char candidate in candidates)
            {
                int count = lines[0].Count(c => c == candidate);

                if (count > bestCount)
                {
                    bestCount = count;
                    spliter = candidate;
                }
            }

            string[] headers = lines[0].Split(spliter);

            string strCmd = $"INSERT INTO {tableName} ({string.Join(",", headers)}) VALUES ";

            foreach (string line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(spliter);
                List<string> values = new List<string>();

                foreach (string part in parts)
                {
                    string value = part.Trim().Trim('"');

                    if (value == "")
                        values.Add("NULL");
                    else if (long.TryParse(value, out _))
                        values.Add(value);
                    else
                        values.Add("'" + value.Replace("'", "''") + "'");
                }

                strCmd += $"({string.Join(",", values)}),";
            }

            string updates = string.Join(",", headers.Select(h => $"{h}=VALUES({h})"));

            return strCmd.TrimEnd(',') + " ON DUPLICATE KEY UPDATE " + updates + ";";
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите таблицу!");
                return;
            }
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV файлы|*.csv|Все файлы|*.*";
                if (ofd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                pathToFile = ofd.FileName;
            }
            if (pathToFile != null)
            {
                try
                {
                    string qweryImport = ImportFromCSV(selectedForImport, pathToFile);
                    Execution.ExecuteQuery(qweryImport, Connection.connection);
                    MessageBox.Show("Успешный импорт данных.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Ошибка при импорте данных. Проверьте формат CSV файла и соответствие структуры таблицы.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        static public void ExportToCSV(string tableName, string filePath, string connectionString)
        {
            string qwery = $"SELECT * FROM {tableName}";
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(qwery, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);

                        using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                        {
                            var columnNames = dt.Columns.Cast<DataColumn>().Select(col => col.ColumnName);
                            writer.WriteLine(string.Join(";", columnNames));

                            foreach (DataRow dataRow in dt.Rows)
                            {
                                string r = string.Join(";", dataRow.ItemArray);
                                writer.WriteLine(r);
                            }
                        }
                    }
                }
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите таблицу!");
                return;
            }
            using (SaveFileDialog svd = new SaveFileDialog())
            {
                svd.Title = "Выберите место для сохранения файла";
                svd.Filter = "CSV файлы|*.csv|Все файлы|*.*";
                svd.DefaultExt = "csv";
                svd.FileName = selectedForExport + "_table";
                if (svd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                pathToFile = svd.FileName;
            }
            if (pathToFile != null)
            {
                try
                {
                    ExportToCSV(selectedForExport, pathToFile, Connection.connection);
                    MessageBox.Show("Успешный экспорт данных.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Ошибка при экспорте данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog svd = new SaveFileDialog())
            {
                svd.Title = "Выберите место для сохранения файла";
                svd.FileName = "backup";
                svd.DefaultExt = "sql";
                if (svd.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
                pathToFile = svd.FileName;
            }
            if (pathToFile != null)
            {
                try
                {
                    Backup.FullBackup(pathToFile);
                }
                catch
                {
                    MessageBox.Show("Ошибка при резервном копировании данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Если текущая база данных существует, то будет перезаписана и система перезапущена.\nПродолжить?", "Информация", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "SQL файлы|*.sql|Все файлы|*.*";
                if (ofd.ShowDialog() != DialogResult.OK)
                    return;
                pathToFile = ofd.FileName;
            }

            string database = UserConfigs.Get("database");

            if (!File.Exists(pathToFile))
            {
                MessageBox.Show("Файл резервной копии не найден.");
                return;
            }
            if (string.IsNullOrEmpty(database) || !Regex.IsMatch(database, @"^[A-Za-z0-9_$]+$"))
            {
                MessageBox.Show("Недопустимое имя базы данных.");
                return;
            }

            try
            {
                Backup.RestoreBackup(pathToFile);
            }
            catch
            {
                MessageBox.Show("Ошибка при восстановлении данных.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Restart();
        }
    }
}
