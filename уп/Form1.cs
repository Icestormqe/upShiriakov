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
            InitializeCaptchaControls();
            GenerateCaptcha();
            Connection.TryToConnect();
            textBox3.UseSystemPasswordChar = true;
        }
        private int countWrong = 0;
        private bool isCaptchaRequired = false;
        private string captchaText;
        private Random random = new Random();

        private Button btnRefreshCaptcha;
        private Timer refreshCooldownTimer;
        private Timer lockoutTimer;
        private int refreshCooldownSeconds = 0;
        private int lockoutSeconds = 0;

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
            Bitmap bmp = new Bitmap(captchaicon.Width, captchaicon.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                DrawText(g);
                AddLines(g, bmp.Width, bmp.Height);
            }

            captchaicon.Image = bmp;
        }
        private void InitializeCaptchaControls()
        {
            btnRefreshCaptcha = new Button
            {
                Text = "↻",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                Size = new Size(45, captchaicon.Height > 0 ? captchaicon.Height : 40),
                Location = new Point(captchaicon.Right + 6, captchaicon.Top),
                Visible = false,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat
            };
            btnRefreshCaptcha.Click += BtnRefreshCaptcha_Click;

            if (captchaicon.Parent != null)
            {
                captchaicon.Parent.Controls.Add(btnRefreshCaptcha);
                btnRefreshCaptcha.BringToFront();
            }

            refreshCooldownTimer = new Timer { Interval = 1000 };
            refreshCooldownTimer.Tick += RefreshCooldownTimer_Tick;

            lockoutTimer = new Timer { Interval = 1000 };
            lockoutTimer.Tick += LockoutTimer_Tick;
        }
        private void BtnRefreshCaptcha_Click(object sender, EventArgs e)
        {
            GenerateCaptcha();
            textBox1.Clear();

            refreshCooldownSeconds = 10;
            btnRefreshCaptcha.Enabled = false;
            btnRefreshCaptcha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshCaptcha.Text = $"{refreshCooldownSeconds}с";
            refreshCooldownTimer.Start();
        }

        private void RefreshCooldownTimer_Tick(object sender, EventArgs e)
        {
            refreshCooldownSeconds--;
            if (refreshCooldownSeconds > 0)
            {
                btnRefreshCaptcha.Text = $"{refreshCooldownSeconds}с";
            }
            else
            {
                refreshCooldownTimer.Stop();
                btnRefreshCaptcha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
                btnRefreshCaptcha.Text = "↻";
                if (lockoutSeconds <= 0)
                {
                    btnRefreshCaptcha.Enabled = true;
                }
            }
        }

        private void StartLockout()
        {
            lockoutSeconds = 5;
            SetControlsEnabled(false);

            label4.Visible = true;
            label4.ForeColor = Color.Red;
            label4.Text = $"Неверная капча! Блокировка: {lockoutSeconds} сек.";

            lockoutTimer.Start();
        }

        private void LockoutTimer_Tick(object sender, EventArgs e)
        {
            lockoutSeconds--;
            if (lockoutSeconds > 0)
            {
                label4.Text = $"Неверная капча! Блокировка: {lockoutSeconds} сек.";
            }
            else
            {
                lockoutTimer.Stop();
                SetControlsEnabled(true);
                label4.Text = "";
                label4.Visible = false;
                textBox1.Focus();
            }
        }
        private void SetControlsEnabled(bool enabled)
        {
            comboBox1.Enabled = enabled;
            textBox3.Enabled = enabled;
            textBox1.Enabled = enabled;
            button1.Enabled = enabled;
            button2.Enabled = enabled;
            button3.Enabled = enabled;

            btnRefreshCaptcha.Enabled = enabled && (refreshCooldownSeconds <= 0);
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
        private void ClearAll()
        {
            textBox1.Clear();
            textBox3.Clear();
            label3.Visible = false;
            label4.Text = "";
            label4.Visible = false;
            captchaicon.Visible = false;
            textBox1.Visible = false;
            btnRefreshCaptcha.Visible = false;
            button2.Visible = false;

            isCaptchaRequired = false;
            countWrong = 0;

            refreshCooldownTimer.Stop();
            refreshCooldownSeconds = 0;
            btnRefreshCaptcha.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRefreshCaptcha.Text = "↻";
            btnRefreshCaptcha.Enabled = true;
        }




        private void Form1_Load(object sender, EventArgs e)
        {
            LoadUsersComboBox();
            label3.Visible = false;
            captchaicon.Visible = false;
            textBox1.Visible = false;
            btnRefreshCaptcha.Visible = false;

        }
        private void OpenMenuByRole(int role)
        {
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

            if (menu != null)
            {
                countWrong = 0;
                this.Hide();

                InactivityManager.Start(); // Запуск отслеживания бездействия
                menu.ShowDialog();
                InactivityManager.Stop();  // Остановка при закрытии меню

                if (!this.IsDisposed)
                {
                    LoadUsersComboBox();
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Для вашей роли не предусмотрено меню", "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void ShowCaptchaBlock()
        {
            isCaptchaRequired = true;
            label3.Visible = true;
            captchaicon.Visible = true;
            textBox1.Visible = true;
            btnRefreshCaptcha.Visible = true;
            button2.Visible = true;

            btnRefreshCaptcha.Location = new Point(captchaicon.Right + 6, captchaicon.Top);
            btnRefreshCaptcha.Height = captchaicon.Height;
        }
        private void ShowInvalidCredentialsError()
        {
            MessageBox.Show(
                "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные",
                "Ошибка авторизации",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            textBox1.Clear();
            textBox3.Clear();
            label4.Text = "";
            GenerateCaptcha();
            countWrong++;

            if (countWrong >= 2)
            {
                ShowCaptchaBlock();
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (isCaptchaRequired)
            {
                if (!string.Equals(textBox1.Text.Trim(), captchaText, StringComparison.OrdinalIgnoreCase))
                {
                    textBox1.Clear();
                    GenerateCaptcha();
                    StartLockout();
                    return;
                }
            }
            if (comboBox1.SelectedValue == null || string.IsNullOrWhiteSpace(textBox3.Text))
            {
                ShowInvalidCredentialsError();
                return;
            }

            string login = comboBox1.SelectedValue.ToString();
            string rawPassword = textBox3.Text;

            if (login == "admin")
            {
                if (rawPassword == "admin")
                {
                    User.Role = 1;
                    User.FIO = "Администратор (по умолчанию)";
                    User.id = 0;
                    OpenMenuByRole(1);
                }
                else
                {
                    ShowInvalidCredentialsError();
                }
                return;
            }

            string hashedPassword = Hasher.GetSha256Hash(rawPassword);

            try
            {
                string query = "SELECT id_role, full_name, id_user FROM users " +
                               "WHERE login=@login AND password=@password LIMIT 1";

                using (MySqlConnection conn = new MySqlConnection(Connection.connection))
                {
                    conn.Open();

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);
                        cmd.Parameters.AddWithValue("@password", hashedPassword);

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

                                OpenMenuByRole(role);
                            }
                            else
                            {
                                ShowInvalidCredentialsError();
                            }
                        }
                    }
                }
            }
            catch
            {
                MessageBox.Show("Ошибка подключения к серверу.", "ОШИБКА", MessageBoxButtons.OK, MessageBoxIcon.Error);

                DialogResult res = MessageBox.Show("Настроить подключение?", "ОШИБКА", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Открываем настройки ТОЛЬКО если пользователь сам нажал "Да"
                if (res == DialogResult.Yes)
                {
                    Форма_настроек formConfig = new Форма_настроек();
                    formConfig.ShowDialog();
                    LoadUsersComboBox();
                }
            }
        }

        private void Form1_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
            {
                InactivityManager.Stop();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Форма_настроек fs = new Форма_настроек();
            this.Hide();
            fs.ShowDialog();
            this.Show();

            LoadUsersComboBox();
        }
    }
}
