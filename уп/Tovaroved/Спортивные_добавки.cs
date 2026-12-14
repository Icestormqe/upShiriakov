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
using System.Xml.Linq;
using MySql.Data.MySqlClient;

using уп.New;

namespace уп
{
    public partial class Спортивные_добавки : Form
    {
        private bool isEditMode = false;
        private string selectedImagePath = null;
        public Спортивные_добавки()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void Спортивные_добавки_Load(object sender, EventArgs e)
        {
            label1.Text = User.FIO;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            fillDataGridView();
            LoadGramms();
            LoadCategories();
            SetFieldsReadOnly(true);
            LoadFotos();

        }


        private void SetFieldsReadOnly(bool readOnly)
        {
            comboBox2.Enabled = !readOnly;
            numericUpDown1.Enabled = !readOnly;
            textBox4.ReadOnly = readOnly;
            textBox5.ReadOnly = readOnly;
            textBox3.ReadOnly = readOnly;
            textBox1.ReadOnly = readOnly;
            comboBox1.Enabled = !readOnly;
        }


        //string path;
        void fillDataGridView(string where = "")
        {
            try
            {
                string con = Connection.connection;
                string query = @"SELECT 
                                        p.fotos AS 'Фото-Карточка',
                                        p.id_product AS 'ID',
                                        c.name AS 'Вид добавки',
                                        p.article AS 'Артикул',
                                        p.name AS 'Название',
                                        p.quantity AS 'Количество',
                                        p.price AS 'Цена',
                                        p.gram AS 'Граммовка',
                                        p.description AS 'Описание'
                                     FROM products p
                                     JOIN category c ON p.id_category = c.id";

                List<string> CmdWhere = new List<string>();

                if (where != "")
                {
                    CmdWhere.Add($"p.article LIKE '{where}%'");
                }

                if (CmdWhere.Count > 0)
                {
                    query += " WHERE " + string.Join(" AND ", CmdWhere);


                }
                Execution.FillDataGridView(query, con, dataGridView1);


                MySqlDataAdapter da = new MySqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].Visible = false;

                label4.Text = "Количество записей: " + dt.Rows.Count.ToString();

            }
            catch (Exception ex)
            {
                //throw;
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }

        }

        private void LoadFotos()
        {

            string query = @"SELECT 
                                        p.fotos AS 'Фото-Карточка',
                                        p.id_product AS 'ID',
                                        c.name AS 'Вид добавки',
                                        p.article AS 'Артикул',
                                        p.name AS 'Название',
                                        p.quantity AS 'Количество',
                                        p.price AS 'Цена',
                                        p.gram AS 'Граммовка',
                                        p.description AS 'Описание'
                                     FROM products p
                                     JOIN category c ON p.id_category = c.id";

            MySqlConnection con = new MySqlConnection(Connection.connection);
            con.Open();
            MySqlCommand cmd = new MySqlCommand(query, con);

            MySqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {

                string photo = reader["Фото-Карточка"].ToString();

                if (photo == "")
                    photo = "photos.png";

                string path = @"./photos/" + photo + ".png";
                if (File.Exists(path))
                {
                    pictureBox1.Image = Image.FromFile(path);
                }
                else
                {
                    pictureBox1.Image = Image.FromFile(@"./photos/photos.png");
                }

            }
            reader.Close();
            con.Close();

        }



        private void LoadCategories()
        {
            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT id, name FROM category";
                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    comboBox1.DataSource = dt;
                    comboBox1.DisplayMember = "name"; 
                    comboBox1.ValueMember = "id";     
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки категорий: " + ex.Message);
                }
            }
        }

        
        private void LoadGramms()
        {
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new object[] { "40", "120", "300", "500", "900" });
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT 
                                        p.id_product AS 'ID',
                                        c.name AS 'Вид добавки',
                                        p.article AS 'Артикул',
                                        p.name AS 'Название',
                                        p.quantity AS 'Количество',
                                        p.price AS 'Цена',
                                        p.gram AS 'Граммовка',
                                        p.description AS 'Описание'
                                     FROM products p
                                     JOIN category c ON p.id_category = c.id
                                     WHERE p.name LIKE @search OR p.article LIKE @search";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + textBox2.Text + "%");

                    MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                    label4.Text = "Количество записей: " + dt.Rows.Count.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при поиске: " + ex.Message);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (!isEditMode)
            {
                isEditMode = true;
                selectedImagePath = null;
                ClearFields();
                ShowImageSafe(@"./photos/photos.png");
                SetFieldsReadOnly(false);
                button3.Text = "Сохранить";
                button3.BackColor = Color.FromArgb(40, 167, 69);
                button3.ForeColor = Color.White;
                button1.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }

            if (comboBox1.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox5.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Заполните категорию, артикул, название и цену!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string normalizedPrice = textBox3.Text.Replace(" ", "").Replace(",", ".");
            if (!decimal.TryParse(normalizedPrice, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal price))
            {
                MessageBox.Show("Введите корректную цену (число)!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int categoryId = 0;
            if (comboBox1.SelectedValue is DataRowView rowView)
                categoryId = Convert.ToInt32(rowView["id"]);
            else if (comboBox1.SelectedValue != null)
                int.TryParse(comboBox1.SelectedValue.ToString(), out categoryId);

            string savedPhotoName = SaveSelectedPhotoToFolder() ?? "photos";

            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();
                    string query = @"INSERT INTO products (id_category, article, name, quantity, price, gram, description, fotos) 
                             VALUES (@id_cat, @article, @name, @qty, @price, @gram, @desc, @fotos)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id_cat", categoryId);
                        cmd.Parameters.AddWithValue("@article", textBox4.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", textBox5.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", numericUpDown1.Value);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@gram", comboBox2.SelectedItem?.ToString() ?? "");
                        cmd.Parameters.AddWithValue("@desc", textBox1.Text.Trim());
                        cmd.Parameters.AddWithValue("@fotos", savedPhotoName);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка добавления товара: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            isEditMode = false;
            selectedImagePath = null;
            SetFieldsReadOnly(true);
            button3.Text = "Добавить";
            button3.BackColor = Color.FromArgb(247, 181, 44);
            button3.ForeColor = Color.FromArgb(24, 24, 24);
            button1.Enabled = true;
            dataGridView1.Enabled = true;
            ClearFields();
            fillDataGridView();
        }

        private void ClearFields()
        {
            textBox4.Clear();
            textBox5.Clear();
            numericUpDown1.Value = 0;
            textBox3.Clear();
            textBox1.Clear();
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null && e.RowIndex >= 0)
            {
                selectedImagePath = null;
                DataGridViewRow row = dataGridView1.CurrentRow;
                textBox4.Text = row.Cells["Артикул"].Value?.ToString();
                textBox5.Text = row.Cells["Название"].Value?.ToString();
                numericUpDown1.Value = Convert.ToInt32(row.Cells["Количество"].Value);
                textBox3.Text = row.Cells["Цена"].Value?.ToString();
                comboBox2.SelectedItem = row.Cells["Граммовка"].Value?.ToString();
                textBox1.Text = row.Cells["Описание"].Value?.ToString();
                comboBox1.Text = row.Cells["Вид добавки"].Value?.ToString();

                string photoName = row.Cells["Фото-Карточка"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(photoName)) photoName = "photos";
                ShowImageSafe(@"./photos/" + photoName + ".png");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице для редактирования!");
                return;
            }

            if (!isEditMode)
            {
                isEditMode = true;
                selectedImagePath = null;
                SetFieldsReadOnly(false);
                button1.Text = "Сохранить";
                button1.BackColor = Color.FromArgb(40, 167, 69);
                button1.ForeColor = Color.White;
                button3.Enabled = false;
                dataGridView1.Enabled = false;
                return;
            }

            int selectedProductId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            string currentPhotoName = dataGridView1.CurrentRow.Cells["Фото-Карточка"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(currentPhotoName)) currentPhotoName = "photos";

            // Если пользователь выбрал новую картинку двойным кликом — берем её имя, иначе оставляем старую
            string newPhotoName = SaveSelectedPhotoToFolder() ?? currentPhotoName;

            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                try
                {
                    conn.Open();
                    string query = @"UPDATE products SET 
                                id_category = @id_cat, 
                                article = @article, 
                                name = @name, 
                                quantity = @qty, 
                                price = @price, 
                                gram = @gram, 
                                description = @desc,
                                fotos = @fotos
                             WHERE id_product = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id_cat", comboBox1.SelectedValue);
                    cmd.Parameters.AddWithValue("@article", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@name", textBox5.Text.Trim());
                    cmd.Parameters.AddWithValue("@qty", numericUpDown1.Value);
                    string priceInput = textBox3.Text.Replace(" ", "").Replace(",", ".");
                    decimal priceValue = Convert.ToDecimal(priceInput, System.Globalization.CultureInfo.InvariantCulture);
                    cmd.Parameters.AddWithValue("@price", priceValue);
                    cmd.Parameters.AddWithValue("@gram", comboBox2.SelectedItem?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@desc", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@fotos", newPhotoName);
                    cmd.Parameters.AddWithValue("@id", selectedProductId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные товара успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    isEditMode = false;
                    selectedImagePath = null;
                    SetFieldsReadOnly(true);
                    button1.Text = "Редактировать";
                    button1.BackColor = Color.FromArgb(250, 245, 235);
                    button1.ForeColor = Color.FromArgb(40, 40, 40);
                    button3.Enabled = true;
                    dataGridView1.Enabled = true;

                    fillDataGridView();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка обновления товара: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите продукт для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите продукт для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int prodId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value);
            string prodName = dataGridView1.CurrentRow.Cells["Название"].Value.ToString();

            var result = MessageBox.Show($"Вы уверены, что хотите удалить продукт {prodName}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    try
                    {
                        con.Open();
                        string query = "DELETE FROM Products WHERE id_product=@id";

                        using (MySqlCommand cmd = new MySqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", prodId);

                            cmd.ExecuteNonQuery();

                            fillDataGridView();


                            ClearFields();
                            UpdateRowsCount();

                        }

                        MessageBox.Show("Продукт успешно удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch
                    {

                        //throw;
                        MessageBox.Show($"Невозможно удалить", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }


        private void UpdateRowsCount()
        {
            int count = dataGridView1.Rows.Count;
            label4.Text = $"Количество записей: {count}";
        }

        private void button4_Click(object sender, EventArgs e)
        {

            //Меню_Продавца mp = new Меню_Продавца();
            //this.Visible = false;
            //mp.ShowDialog();
            //this.Visible = true;
            this.Close();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (!isEditMode)
            {
                MessageBox.Show("Чтобы изменить изображение, сначала нажмите «Добавить» или «Редактировать».",
                                "Подсказка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Выберите изображение товара";
                ofd.Filter = "Изображения (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    selectedImagePath = ofd.FileName;
                    ShowImageSafe(selectedImagePath);
                }
            }
        }
        private void ShowImageSafe(string filePath)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            if (File.Exists(filePath))
            {
                using (Image temp = Image.FromFile(filePath))
                {
                    pictureBox1.Image = new Bitmap(temp);
                }
            }
            else if (File.Exists(@"./photos/photos.png"))
            {
                using (Image temp = Image.FromFile(@"./photos/photos.png"))
                {
                    pictureBox1.Image = new Bitmap(temp);
                }
            }
        }
        private string SaveSelectedPhotoToFolder()
        {
            if (string.IsNullOrEmpty(selectedImagePath) || !File.Exists(selectedImagePath))
                return null;

            string photosDir = Path.Combine(Application.StartupPath, "photos");
            Directory.CreateDirectory(photosDir);

            string newFileNameWithoutExt = "prod_" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
            string destFullPath = Path.Combine(photosDir, newFileNameWithoutExt + ".png");

            using (Image img = Image.FromFile(selectedImagePath))
            {
                img.Save(destFullPath, System.Drawing.Imaging.ImageFormat.Png);
            }

            return newFileNameWithoutExt;
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
  
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodNum(sender, e);
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodRus(sender, e);

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
           
            
        }
    }
}
    