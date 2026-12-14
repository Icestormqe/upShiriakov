using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using уп.New;

namespace уп
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GenerateCaptcha();
            Connection.TryToConnect();
            textBox3.UseSystemPasswordChar = true;
        }
        string connection;
        int countWrong;
        string h;

        private string captchaText;
        private Random random = new Random();

        private void LoadUsersComboBox()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("login", typeof(string));
            dt.Columns.Add("full_name", typeof(string));

            // Учетная запись по умолчанию (не хранится в БД)
            dt.Rows.Add("admin", "Администратор (по умолчанию)");

            try
            {
                using (MySqlConnection conn = new MySqlConnection(Connection.connection))
                {
                    conn.Open();
                    string query = "SELECT login, full_name FROM users";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dt.Rows.Add(reader["login"].ToString(), reader["full_name"].ToString());
                        }
                    }
                }

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "full_name"; // Отображаем ФИО
                comboBox1.ValueMember = "login";       // Обрабатываем по логину
            }
            catch
            {
                // Если БД недоступна при старте, в списке останется только admin по умолчанию
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "full_name";
                comboBox1.ValueMember = "login";
            }
        }


        private void GenerateCaptcha()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            captchaText = "";

            for (int i = 0; i < 6; i++)
            {
                captchaText += chars[random.Next(chars.Length)];
            }

            DrawCaptcha();
        }
        private void DrawCaptcha()
        {
            Bitmap bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                DrawText(g);
                AddLines(g, bmp.Width, bmp.Height);
            }

            pictureBox1.Image = bmp;
        }

        private void DrawText(Graphics g)
        {
            Font font = new Font("Arial", 18, FontStyle.Bold);
            Brush brush = new SolidBrush(Color.Black);
            for (int i = 0; i < captchaText.Length; i++)
            {
                int offsetX = random.Next(-3, 3);
                int offsetY = random.Next(-3, 3);
                float x = 20 + i * 25 + offsetX;
                float y = 10 + offsetY;
                float angle = random.Next(-10, 10) * 0.1f;
                g.TranslateTransform(x, y);
                g.RotateTransform(angle);
                g.DrawString(captchaText[i].ToString(), font, brush, 0, 0);

                g.ResetTransform();
            }
        }
        private void AddLines(Graphics g, int width, int height)
        {
            for (int i = 0; i < 3; i++)
            {
                Pen pen = new Pen(Color.FromArgb(random.Next(100, 200),
                    random.Next(100, 200), random.Next(100, 200)), 1);

                int x1 = random.Next(width);
                int y1 = random.Next(height);
                int x2 = random.Next(width);
                int y2 = random.Next(height);

                g.DrawLine(pen, x1, y1, x2, y2);
            }
        }
        int checkcaptcha;
        
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }
        void ClearAll()
        {
            textBox1.Clear();
            textBox3.Clear();
            label3.Visible = false;
            label4.Text = "";
            label4.Visible = false;
            pictureBox1.Visible = false;
            textBox3.Visible = false;
            button2.Visible = false;
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            LoadUsersComboBox();

        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(Connection.connection);
            try
            {
                string login = comboBox1.SelectedValue.ToString(); 
                string password = textBox3.Text;

                string query = "SELECT id_role, full_name, id_user FROM users " +
                               "WHERE login=@login AND password=@password LIMIT 1";

                using (MySqlConnection conn = new MySqlConnection(Connection.connection))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", password);



                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int role = Convert.ToInt32(reader["id_role"]);
                                string fio = reader["full_name"].ToString();
                                int id = Convert.ToInt32(reader["id_user"]);

                                User.Role = role;
                                User.FIO = fio;
                                User.id = id;

                                Form menu = null;

                                switch (role)
                                {
                                    case 1:
                                        menu = new Меню_Администратора();
                                        ClearAll();
                                        break;

                                    case 2:
                                        menu = new Меню_Товароведа();
                                        ClearAll();
                                        break;

                                    case 3:
                                        menu = new Меню_Продавца();
                                        ClearAll();
                                        break;
                                }
                                if (textBox3.Text == captchaText)
                                {
                                    label4.Text = "Правильно!";
                                    label4.ForeColor = Color.Green;
                                    checkcaptcha = 1;

                                    button1.Enabled = true;
                                }
                                else
                                {
                                    label4.Text = "Неправильно. Попробуйте еще раз.";
                                    label4.ForeColor = Color.Red;
                                    GenerateCaptcha();
                                    textBox3.Clear();
                                    textBox3.Focus();
                                    checkcaptcha = 0;

                                }

                                if (menu != null)
                                {
                                    countWrong = 0;
                                    this.Hide();
                                    menu.ShowDialog();
                                    this.Show();
                                }
                                else
                                {
                                    MessageBox.Show("Для вашей роли не предусмотрено меню", "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                }
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль");
                                textBox1.Clear();
                                textBox3.Clear();
                                label4.Text = "";
                                GenerateCaptcha();
                                countWrong++;
                            }
                        }
                    }
                }
            }
            catch
            {
                //throw;
                MessageBox.Show($"Ошибка подключения к серверу.", "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult res = MessageBox.Show("Настроить подключение?", "ОШИБКА", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (res == DialogResult.Yes)
                {
                    Форма_настроек formConfig = new Форма_настроек();
                    formConfig.ShowDialog();
                }
                else
                {
                    Environment.Exit(0);
                   
                }
            }
            if (countWrong > 2)
            {
                label3.Visible = true;
                pictureBox1.Visible = true;
                textBox1.Visible = true;
                button2.Visible = true;
                button1.Enabled = false;
            }

        }
    }
}
