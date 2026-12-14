using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using уп.New;

namespace уп
{
    public partial class Просмотр_товаров : Form
    {

        private DataTable ordersTable = new DataTable();
        public Просмотр_товаров()
        {
            InitializeComponent();
        }

        private void Просмотр_товаров_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;
            ConfigureDataGridView();
            fillDataGridView();
        }
        void fillDataGridView(string where = "")
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    string query = @"SELECT 
                                        p.fotos AS 'Фото',
                                        p.id_product AS 'ID',
                                        c.name AS 'Категория',
                                        p.article AS 'Артикул',
                                        p.name AS 'Название',
                                        p.quantity AS 'Количество',
                                        p.price AS 'Цена',
                                        p.gram AS 'Граммовка',
                                        p.description AS 'Описание',
                                        p.fotos AS 'Фото'
                                     FROM products p
                                     JOIN category c ON p.id_category = c.id";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dataGridView1.DataSource = dt;

                        // Скрываем технические колонки в таблице, чтобы не загромождать экран продавцу
                        if (dataGridView1.Columns["Фото"] != null) dataGridView1.Columns["Фото"].Visible = false;
                        if (dataGridView1.Columns["ID"] != null) dataGridView1.Columns["ID"].Visible = false;

                        // Выводим количество записей
                        label4.Text = "Количество записей: " + dt.Rows.Count.ToString();

                        // Считаем общую стоимость всех товаров на складе (Цена * Количество)
                        decimal totalWarehouseCost = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            decimal price = row["Цена"] != DBNull.Value ? Convert.ToDecimal(row["Цена"]) : 0;
                            int qty = row["Количество"] != DBNull.Value ? Convert.ToInt32(row["Количество"]) : 0;
                            totalWarehouseCost += price * qty;
                        }
                        label7.Text = totalWarehouseCost.ToString("N2") + " руб.";

                        // Отображаем информацию о первом товаре при загрузке
                        if (dt.Rows.Count > 0)
                        {
                            DisplayProductDetails(dataGridView1.Rows[0]);
                        }
                        else
                        {
                            ClearProductDetails();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadFotos(string photoName)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            string baseFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "photos");
            string defaultPath = Path.Combine(baseFolder, "1.png"); // Картинка по умолчанию
            string targetPath = defaultPath;

            if (!string.IsNullOrWhiteSpace(photoName))
            {
                string fileName = photoName.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                                  ? photoName
                                  : photoName + ".png";

                string fullPath = Path.Combine(baseFolder, fileName);
                if (File.Exists(fullPath))
                {
                    targetPath = fullPath;
                }
            }

            if (File.Exists(targetPath))
            {
                using (var stream = new FileStream(targetPath, FileMode.Open, FileAccess.Read))
                {
                    pictureBox1.Image = Image.FromStream(stream);
                }
            }
        }

        private void ConfigureDataGridView()
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                DisplayProductDetails(dataGridView1.CurrentRow);
            }
        }

        private void DisplayProductDetails(DataGridViewRow row)
        {
            string desc = row.Cells["Описание"].Value?.ToString() ?? "Нет описания";
            string qty = row.Cells["Количество"].Value?.ToString() ?? "0";
            string price = row.Cells["Цена"].Value?.ToString() ?? "0";
            string article = row.Cells["Артикул"].Value?.ToString() ?? "-";
            string photoName = row.Cells["Фото"].Value?.ToString() ?? "";

            label5.Text = "Описание: " + desc;
            label9.Text = "Количество: " + qty + " шт.";
            label8.Text = "Цена: " + price + " руб.";
            label10.Text = "Артикул: " + article;

            LoadFotos(photoName);
        }

        private void button4_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null && e.RowIndex >= 0)
            {
                DisplayProductDetails(dataGridView1.CurrentRow);
            }


        }
        private void ClearProductDetails()
        {
            label5.Text = "Описание: -";
            label9.Text = "Количество: 0";
            label8.Text = "Цена: 0";
            label10.Text = "Артикул: -";

            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }
        }

        // 5. Кнопка "В меню"

    }
}
