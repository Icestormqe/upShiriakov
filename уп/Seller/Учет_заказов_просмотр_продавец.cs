using MySql.Data.MySqlClient;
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
    public partial class Учет_заказов_просмотр_продавец : Form
    {
       

        public Учет_заказов_просмотр_продавец()
        {
            InitializeComponent();
          
        }

        private void Учет_заказов_просмотр_Load(object sender, EventArgs e)
        {
            label7.Text = "ФИО: " + User.FIO;

            ConfigureDataGridView();
            LoadAllOrdersForSeller();
            
        }
        private void LoadAllOrdersForSeller()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();
                    string query = @"SELECT 
                                o.id_order AS '№ Заказа',
                                o.order_date AS 'Дата заказа',
                                u.full_name AS 'Продавец',
                                c.full_name AS 'Клиент',
                                o.total_cost AS 'Итого'
                             FROM orders o
                             LEFT JOIN Users u ON o.id_user = u.id_user
                             LEFT JOIN Clients c ON o.id_client = c.id_client
                             ORDER BY o.id_order DESC;";

                    using (MySqlDataAdapter da = new MySqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                        label11.Text = "Количество записей: " + dt.Rows.Count.ToString();

                        // Считаем общую сумму всех заказов (для правого нижнего угла "Сумма заказов:")
                        decimal allOrdersSum = 0;
                        foreach (DataRow row in dt.Rows)
                        {
                            if (row["Итого"] != DBNull.Value)
                                allOrdersSum += Convert.ToDecimal(row["Итого"]);
                        }
                        label12.Text = "Сумма заказов: " + allOrdersSum.ToString("N2") + " руб.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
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

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                DisplaySelectedOrder(dataGridView1.CurrentRow);
            }
        }

        private void DisplaySelectedOrder(DataGridViewRow row)
        {
            label16.Text = row.Cells["№ Заказа"].Value?.ToString() ?? "-";
            label13.Text = row.Cells["Продавец"].Value != DBNull.Value ? row.Cells["Продавец"].Value.ToString() : "Не указан";

            // ⚠️ Замените labelClient на точное имя (Name) надписи напротив слова "Клиент"
            label17.Text = row.Cells["Клиент"].Value != DBNull.Value ? row.Cells["Клиент"].Value.ToString() : "Не указан";

            if (row.Cells["Дата заказа"].Value != DBNull.Value && DateTime.TryParse(row.Cells["Дата заказа"].Value.ToString(), out DateTime dt))
            {
                label4.Text = dt.ToShortDateString();
            }
            else
            {
                label4.Text = "-";
            }

            decimal orderSum = row.Cells["Итого"].Value != DBNull.Value ? Convert.ToDecimal(row.Cells["Итого"].Value) : 0;
            label3.Text = orderSum.ToString("N2") + " руб."; // Стоимость
            label1.Text = orderSum.ToString("N2") + " руб."; // Итого
        }

        private void ClearOrderHeader()
        {
            label16.Text = "-";
            label13.Text = "-";
            label5.Text = "-";
            label4.Text = "-";
            label3.Text = "0.00 руб.";
            label1.Text = "0.00 руб.";
        }
    }
}
