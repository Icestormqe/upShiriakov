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

namespace уп.Admin
{
    public partial class Категория : Form
    {
        public Категория()
        {
            InitializeComponent();
        }

        private bool isAdding = false;
        private bool isEditing = false;
        private int selectedCategoryId = 0;

        private void Категория_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;
            fillDataGridView();
            ResetFormState();

        }

        private void fillDataGridView(string search = "")
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();
                    string query = "SELECT id AS 'ID', name AS 'Название категории' FROM category";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        query += " WHERE name LIKE @search";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        if (!string.IsNullOrWhiteSpace(search))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + search.Trim() + "%");
                        }

                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            dataGridView1.DataSource = dt;
                            label4.Text = "Количество записей: " + dt.Rows.Count.ToString();

                            if (dataGridView1.Columns["ID"] != null)
                            {
                                dataGridView1.Columns["ID"].Visible = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки категорий: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!isAdding)
            {
                isAdding = true;
                textBox1.Enabled = true;
                textBox1.Clear();
                textBox1.Focus();

                button3.Text = "Сохранить";
                button3.BackColor = Color.LightGreen;

                button1.Enabled = false;
                button2.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }
            string catName = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(catName))
            {
                MessageBox.Show("Введите название категории!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();
                    string checkQuery = "SELECT COUNT(*) FROM category WHERE LOWER(name) = LOWER(@name)";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@name", catName);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("Категория с таким названием уже существует!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            textBox1.Focus();
                            textBox1.SelectAll();
                            return; 
                        }
                    }

                    string query = "INSERT INTO category (name) VALUES (@name)";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", catName);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Категория успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetFormState();
                fillDataGridView(textBox1.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!isEditing)
            {
                if (dataGridView1.CurrentRow == null || selectedCategoryId == 0)
                {
                    MessageBox.Show("Выберите категорию из таблицы для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                isEditing = true;
                textBox1.Enabled = true;
                textBox1.Focus();

                button1.Text = "Сохранить";
                button1.BackColor = Color.LightGreen;

                button3.Enabled = false;
                button2.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }

            string catName = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(catName))
            {
                MessageBox.Show("Название категории не может быть пустым!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();
                    string query = "UPDATE category SET name = @name WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@name", catName);
                        cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Категория успешно изменена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetFormState();
                fillDataGridView(textBox2.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при редактировании: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || selectedCategoryId == 0)
            {
                MessageBox.Show("Выберите категорию из таблицы для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Вы действительно хотите удалить категорию «{textBox1.Text}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection con = new MySqlConnection(Connection.connection))
                    {
                        con.Open();
                        string query = "DELETE FROM category WHERE id = @id";

                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", selectedCategoryId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Категория удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetFormState();
                    fillDataGridView(textBox2.Text);
                }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    MessageBox.Show("Нельзя удалить эту категорию, так как к ней привязаны товары в таблице продуктов!", "Запрещено", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Меню_Администратора md = new Меню_Администратора();
            //this.Visible = false;
            //md.ShowDialog();
            //this.Visible = true;
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            fillDataGridView(textBox2.Text);

        }
        private void ResetFormState()
        {
            isAdding = false;
            isEditing = false;
            textBox1.Enabled = false;
            textBox1.Clear();
            button3.Text = "Добавить";
            button3.BackColor = SystemColors.Control;
            button3.Enabled = true;
            button1.Text = "Редактировать";
            button1.BackColor = SystemColors.Control;
            button1.Enabled = true;
            button2.Enabled = true;
            dataGridView1.Enabled = true;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (isAdding || isEditing) return;

            if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Index >= 0)
            {
                selectedCategoryId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
                textBox1.Text = dataGridView1.CurrentRow.Cells["Название категории"].Value?.ToString() ?? "";
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);
        }
    }
}
    

