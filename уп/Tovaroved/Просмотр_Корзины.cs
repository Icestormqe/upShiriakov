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

namespace уп.Tovaroved
{
    public partial class Просмотр_Корзины : Form
    {
        public Просмотр_Корзины(int oderId)
        {
            InitializeComponent();
            Id = oderId;
            Fill_DataGridView();
            LoadStatus();
            LoadDate();
            
        }

        private void Просмотр_Корзины_Load(object sender, EventArgs e)
        {
            label3.Text = User.FIO;

        }
         int Id;
        public event Action StatusUpdated;


        public void Fill_DataGridView()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    // Запрос под вашу точную структуру таблицы ordercomposition и products
                    string query = @"SELECT 
                                p.article AS 'Артикул',
                                p.name AS 'Название товара',
                                oc.quantity AS 'Количество',
                                oc.cost AS 'Цена'
                             FROM ordercomposition oc
                             INNER JOIN products p ON oc.id_product = p.id_product
                             WHERE oc.id_order = @orderId;";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@orderId", Id);

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable table = new DataTable();
                            da.Fill(table);
                            dataGridView1.DataSource = table;
                            dataGridView1.ClearSelection();
                            dataGridView1.CurrentCell = null;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadStatus()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    using (MySqlDataAdapter da = new MySqlDataAdapter("SELECT id_status, status FROM orderstatuses", con))
                    {
                        DataTable table = new DataTable();
                        da.Fill(table);

                        comboBox1.DataSource = table;
                        comboBox1.DisplayMember = "status";
                        comboBox1.ValueMember = "id_status";
                    }

                    string statusQuery = "SELECT id_status FROM orders WHERE id_order = @orderId;";
                    using (MySqlCommand cmd = new MySqlCommand(statusQuery, con))
                    {
                        cmd.Parameters.AddWithValue("@orderId", Id);
                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            int currentStatus = Convert.ToInt32(result);
                            comboBox1.SelectedValue = currentStatus;

                            ApplyEditPermissions(currentStatus);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки статусов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ApplyEditPermissions(int statusId)
        {
            bool canEdit = (statusId == 3);
            comboBox1.Enabled = canEdit;
            button1.Enabled = canEdit;
        }


        private void LoadDate()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    string query = "SELECT order_date, total_cost FROM orders WHERE id_order = @orderId;";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@orderId", Id);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (DateTime.TryParse(reader["order_date"].ToString(), out DateTime dt))
                                {
                                    label5.Text = dt.ToShortDateString(); 
                                }
                                label7.Text += reader["total_cost"].ToString() + " руб.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных заказа: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedValue == null)
                return;

            try
            {
                int newStatus = Convert.ToInt32(comboBox1.SelectedValue);

                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();
                    string query = @"UPDATE orders 
                                     SET id_status = @StatusOrder
                                     WHERE id_order = @OrderId;";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StatusOrder", newStatus);
                        cmd.Parameters.AddWithValue("@OrderId", Id);
                        cmd.ExecuteNonQuery();
                    }
                }

                StatusUpdated?.Invoke();

                ApplyEditPermissions(newStatus);

                MessageBox.Show("Статус заказа успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления статуса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
