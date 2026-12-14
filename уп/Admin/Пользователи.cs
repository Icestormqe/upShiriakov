using MySql.Data.MySqlClient;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using уп.New;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace уп
{
    public partial class Пользователи : Form
    {
        public Пользователи()
        {
            InitializeComponent();
        }
        private int revealedPasswordRow = -1;

        private void Пользователи_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;
            fillDataGridView();
            LoadRoles();
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            UpdateRowsCount();

        }

        void fillDataGridView(string where ="")
        {
            try
            {
                string con = Connection.connection;
                string query = @"SELECT users.id_user,
                                users.full_name AS 'ФИО',
                                roles.role AS 'Роль', 
                                users.login AS 'Логин', 
                                users.password AS 'Пароль' 
                                FROM users
                                INNER JOIN roles ON users.id_role = roles.id_role";
                Execution.FillDataGridView(query, con, dataGridView1);
                dataGridView1.Columns[0].Visible = false;

                List<string> CmdWhere = new List<string>();

                if (where != "")
                {
                    CmdWhere.Add($"users.full_name LIKE '{where}%'");
                }

                if (CmdWhere.Count > 0)
                {
                    query += " WHERE " + string.Join(" AND ", CmdWhere);


                }
                Execution.FillDataGridView(query, con, dataGridView1);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }
        private void LoadRoles()
        {
            comboBox1.Items.Clear();
            comboBox1.DisplayMember = "Text";
            comboBox1.ValueMember = "Value";

            comboBox1.Items.Add(new { Text = "Администратор", Value = 1 });
            comboBox1.Items.Add(new { Text = "Товаровед", Value = 2 });
            comboBox1.Items.Add(new { Text = "Продавец", Value = 3 });

            comboBox1.SelectedIndex = 0; 
        }
        

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            try
            {
                fillDataGridView(textBox2.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
            //string keyword = textBox2.Text.Trim();
            //using (MySqlConnection con = new MySqlConnection(Connection.connection))
            //{
            //    try
            //    {
            //        con.Open();
            //        string query = @"SELECT u.id_user AS 'ID', u.full_name AS 'ФИО', u.login AS 'Логин', u.password AS 'Пароль', r.name AS 'Роль' 
            //                         FROM Users u 
            //                         INNER JOIN Roles r ON u.id_role = r.id_role
            //                         WHERE u.full_name LIKE @key OR u.login LIKE @key";

            //        MySqlCommand cmd = new MySqlCommand(query, con);
            //        cmd.Parameters.AddWithValue("@key", $"%{keyword}%");

            //        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            //        DataTable dt = new DataTable();
            //        adapter.Fill(dt);

            //        dataGridView1.DataSource = dt;
            //        label4.Text = $"Количество записей: {dt.Rows.Count}";
            //    }
            //    catch (Exception ex)
            //    {
            //        System.Diagnostics.Debug.WriteLine(ex.Message);
            //    }
            //}

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox6.Text) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля ввода!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dynamic selectedRole = comboBox1.SelectedItem;
            int roleId = selectedRole.Value;
            string hashedPassword = Hasher.GetSha256Hash(textBox6.Text.Trim());

            using (MySqlConnection con = new MySqlConnection(Connection.connection))
            {
                try
                {
                    con.Open();
                    string query = "INSERT INTO Users (full_name, login, password, id_role) VALUES (@name, @login, @pass, @role)";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", hashedPassword);
                    cmd.Parameters.AddWithValue("@role", roleId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Пользователь успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    fillDataGridView();
                    UpdateRowsCount();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка добавления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void ClearInputs()
        {
            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
            textBox1.Clear();
            textBox4.Clear();
            textBox6.Clear();
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
        }
        int selectesRowIndex = -1;
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя в таблице для редактирования!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox4.Text) || string.IsNullOrEmpty(textBox6.Text) || comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Заполните все поля ввода!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_user"].Value);
            string currentDbHash = dataGridView1.CurrentRow.Cells["Пароль"].Value.ToString();
            string enteredPassword = textBox6.Text.Trim();

            // Если пароль не изменялся (равен текущему хешу из таблицы), не хешируем его повторно
            string passwordToSave = (enteredPassword == currentDbHash)
                ? currentDbHash
                : Hasher.GetSha256Hash(enteredPassword);

            dynamic selectedRole = comboBox1.SelectedItem;
            int roleId = selectedRole.Value;

            using (MySqlConnection con = new MySqlConnection(Connection.connection))
            {
                try
                {
                    con.Open();
                    string query = "UPDATE Users SET full_name=@name, login=@login, password=@pass, id_role=@role WHERE id_user=@id";
                    MySqlCommand cmd = new MySqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@login", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", passwordToSave);
                    cmd.Parameters.AddWithValue("@role", roleId);
                    cmd.Parameters.AddWithValue("@id", userId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные пользователя обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    fillDataGridView();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка обновления: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите пользователя для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_user"].Value);
            string userName = dataGridView1.CurrentRow.Cells["ФИО"].Value.ToString();

            if (userId == User.id)
            {
                MessageBox.Show("Вы не можете удалить собственную учетную запись, под которой выполнен вход в программу!",
                                "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить пользователя {userName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM Users WHERE id_user=@id";

                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);
                            cmd.ExecuteNonQuery();

                            fillDataGridView();
                            ClearInputs();
                            UpdateRowsCount();
                        }

                        MessageBox.Show("Пользователь успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch
                    {
                        MessageBox.Show("Невозможно удалить пользователя подкоторым ты зашел", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }




        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex].Name == "Пароль" ||
                dataGridView1.Columns[e.ColumnIndex].HeaderText == "Пароль")
            {
                revealedPasswordRow = (revealedPasswordRow == e.RowIndex) ? -1 : e.RowIndex;
                dataGridView1.InvalidateColumn(e.ColumnIndex);
            }
            else if (revealedPasswordRow != -1)
            {
                revealedPasswordRow = -1;
                dataGridView1.Refresh();
            }

            if (dataGridView1.CurrentRow != null)
            {
                textBox1.Text = dataGridView1.CurrentRow.Cells["ФИО"].Value.ToString();
                textBox4.Text = dataGridView1.CurrentRow.Cells["Логин"].Value.ToString();
                textBox6.Text = dataGridView1.CurrentRow.Cells["Пароль"].Value.ToString();

                textBox6.UseSystemPasswordChar = true;

                string roleText = dataGridView1.CurrentRow.Cells["Роль"].Value.ToString();
                comboBox1.SelectedIndex = comboBox1.FindStringExact(roleText);
            }
        }

        private void UpdateRowsCount()
        {
            int count = dataGridView1.Rows.Count;
            label4.Text = $"Количество записей: {count}";
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Columns[e.ColumnIndex].HeaderText == "Пароль" && e.Value != null)
            {
                if (e.RowIndex != revealedPasswordRow)
                {
                    e.Value = "●●●●●●●●";
                    e.FormattingApplied = true;
                }
            }
        }

        private void textBox6_DoubleClick(object sender, EventArgs e)
        {
            textBox6.UseSystemPasswordChar = !textBox6.UseSystemPasswordChar;

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);

        }

        private void textBox6_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodEng(sender, e);
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodEng(sender, e);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Введите ФИО
            textBox6.Clear(); // Введите пароль
            textBox4.Clear(); // Логин
            textBox2.Clear(); // Поиск

            comboBox1.SelectedIndex = -1;

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;

            // selectedUserId = 0; 
        }
    }
}


