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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;

namespace уп
{
    public partial class Клиенты : Form
    {
        public Клиенты()
        {
            InitializeComponent();
        }
        string selectedId = "";
        private bool isPhoneHidden = true;
        private string realPhoneValue = "";

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Клиенты_Load(object sender, EventArgs e)
        {
            label7.Text = User.FIO;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            fillDataGridView();
            maskedTextBox1.DoubleClick += maskedTextBox1_DoubleClick;
        }
        void fillDataGridView(string phone = "", string surname = "")
        {
            string query = "SELECT id_client, full_name AS \"ФИО клиента\", phone_number AS \"Номер телефона\" FROM clients"; 
            Execution.FillDataGridView(query, Connection.connection, dataGridView1);
            dataGridView1.Columns[0].Visible = false;
        }

        private bool isEditMode = false;
        private void button3_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                isEditMode = true;
                realPhoneValue = "";
                isPhoneHidden = false;

                textBox1.ReadOnly = false;
                maskedTextBox1.ReadOnly = false;
                maskedTextBox1.Mask = "+7-000-000-0000"; // Обязательно возвращаем маску ввода

                textBox1.Clear();
                maskedTextBox1.Clear();

                button3.Text = "Сохранить";
                button3.BackColor = Color.LightGreen;
                button5.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) || !maskedTextBox1.MaskFull)
            {
                MessageBox.Show("Заполните ФИО и номер телефона!",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                isEditMode = false;
                textBox1.ReadOnly = true;
                maskedTextBox1.ReadOnly = true;

                button3.Text = "Добавить";
                button3.UseVisualStyleBackColor = true;
                button5.Enabled = true;
                dataGridView1.Enabled = true;

                textBox1.Clear();
                maskedTextBox1.Clear();
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();

                    string check = "SELECT COUNT(*) FROM clients WHERE phone_number = @phone";
                    using (MySqlCommand cmd = new MySqlCommand(check, conn))
                    {
                        cmd.Parameters.AddWithValue("@phone", maskedTextBox1.Text.Trim());

                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Клиент с таким номером телефона уже существует!");
                            return;
                        }
                    }

                    string query = "INSERT INTO clients (full_name, phone_number) VALUES (@name, @phone)";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", maskedTextBox1.Text.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления клиента: " + ex.Message);
                    return;
                }
            }

            MessageBox.Show("Клиент успешно добавлен!");

            isEditMode = false;
            textBox1.ReadOnly = true;
            maskedTextBox1.ReadOnly = true;
            button3.Text = "Добавить";
            button3.BackColor = SystemColors.Control;
            button3.UseVisualStyleBackColor = true;
            button5.Enabled = true;
            dataGridView1.Enabled = true;

            textBox1.Clear();
            maskedTextBox1.Clear();

            fillDataGridView();

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                textBox1.Text = row.Cells["ФИО клиента"].Value?.ToString();
                SetMaskedPhone(row.Cells["Номер телефона"].Value?.ToString() ?? "");

                button5.Enabled = true;
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для редактирования!");
                return;
            }

            if (!isEditMode)
            {
                isEditMode = true;
                textBox1.ReadOnly = false;

                // При входе в режим редактирования раскрываем полный номер и включаем маску для правки
                maskedTextBox1.Mask = "+7-000-000-0000";
                maskedTextBox1.Text = realPhoneValue;
                maskedTextBox1.ReadOnly = false;
                isPhoneHidden = false;

                button5.Text = "Сохранить";
                button5.BackColor = Color.LightGreen;
                button3.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text) || !maskedTextBox1.MaskFull)
            {
                MessageBox.Show("Заполните ФИО и полный номер телефона!");
                return;
            }

            int selectedId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_client"].Value);
            // Берем реальный номер (на случай если пользователь снова скрыл поле двойным кликом)
            string phoneToSave = isPhoneHidden ? realPhoneValue : maskedTextBox1.Text.Trim();

            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();

                    string check = "SELECT COUNT(*) FROM clients WHERE phone_number = @phone AND id_client != @id";
                    using (MySqlCommand cmd = new MySqlCommand(check, conn))
                    {
                        cmd.Parameters.AddWithValue("@phone", phoneToSave);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                        {
                            MessageBox.Show("Другой клиент уже использует этот номер телефона!");
                            return;
                        }
                    }

                    string query = @"UPDATE clients 
                             SET full_name = @name, phone_number = @phone 
                             WHERE id_client = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", phoneToSave);
                        cmd.Parameters.AddWithValue("@id", selectedId);

                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления клиента: " + ex.Message);
                    return;
                }
            }

            MessageBox.Show("Данные клиента успешно обновлены!");

            isEditMode = false;
            realPhoneValue = "";
            textBox1.ReadOnly = true;
            maskedTextBox1.ReadOnly = true;
            button5.Text = "Редактировать";
            button5.BackColor = SystemColors.Control;
            button5.UseVisualStyleBackColor = true;
            button3.Enabled = true;
            dataGridView1.Enabled = true;

            textBox1.Clear();
            maskedTextBox1.Clear();

            fillDataGridView();

            dataGridView1.ClearSelection();
            dataGridView1.CurrentCell = null;
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            button5.Enabled = dataGridView1.SelectedRows.Count > 0;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedClientId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["id_client"].Value);
            string clientFio = dataGridView1.CurrentRow.Cells["ФИО клиента"].Value.ToString();

            using (Новый_заказ new_1 = new Новый_заказ(selectedClientId, clientFio))
            {
                this.Visible = false;
                new_1.ShowDialog();
                this.Visible = true;
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 &&
               (dataGridView1.Columns[e.ColumnIndex].HeaderText == "Номер телефона" ||
                dataGridView1.Columns[e.ColumnIndex].Name == "Номер телефона") &&
                e.Value != null)
            {
                string phone = e.Value.ToString();
                e.Value = MaskPhone(phone);
                e.FormattingApplied = true;
            }
        }
        private string MaskPhone(string phone)
        {
            string digits = new string(phone.Where(char.IsDigit).ToArray());
            if (digits.Length < 4) return phone;

            string last4 = digits.Substring(digits.Length - 4);
            return $"+7-***-***-{last4}";
        }
        private void SetMaskedPhone(string fullPhone)
        {
            realPhoneValue = fullPhone;
            isPhoneHidden = true;

            maskedTextBox1.Mask = "";
            maskedTextBox1.Text = MaskPhone(realPhoneValue);
            maskedTextBox1.ReadOnly = true;
        }

        private void maskedTextBox1_DoubleClick(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(realPhoneValue)) return;

            if (isPhoneHidden)
            {
                maskedTextBox1.Mask = "+7-000-000-0000";
                maskedTextBox1.Text = realPhoneValue;
                maskedTextBox1.ReadOnly = !isEditMode;
                isPhoneHidden = false;
            }
            else
            {
                if (isEditMode && maskedTextBox1.MaskFull)
                {
                    realPhoneValue = maskedTextBox1.Text.Trim();
                }
                maskedTextBox1.Mask = "";
                maskedTextBox1.Text = MaskPhone(realPhoneValue);
                maskedTextBox1.ReadOnly = true;
                isPhoneHidden = true;
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);
        }

        private void maskedTextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodNum(sender, e);
        }
    }
}
