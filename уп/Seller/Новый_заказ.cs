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
using Word = Microsoft.Office.Interop.Word;



namespace уп
{
    public partial class Новый_заказ : Form
    {
        private DataTable dtProducts = new DataTable();
        private DataTable dtCart = new DataTable();


        private int orderNumber = 1;
        private void SetupEvents()
        {
            this.textBox2.TextChanged += textBox2_TextChanged;       // Поиск по артикулу
            this.dataGridView1.CellClick += dataGridView1_CellClick; // Выбор товара

   
            this.pictureBox2.Click += pictureBox2_Click; // Стрелка вправо (в корзину)
            this.pictureBox3.Click += pictureBox3_Click; // Стрелка влево (из корзины)

          
            this.radioButton1.CheckedChanged += Discount_CheckedChanged;
            this.radioButton2.CheckedChanged += Discount_CheckedChanged;
            this.radioButton3.CheckedChanged += Discount_CheckedChanged;

            this.button1.Click += button1_Click; // Оформить заказ
            this.button3.Click += button3_Click; // Отмена
        }
        private int? _clientId;
        public Новый_заказ()
        {
            InitializeComponent();
            SetupEvents();
            _clientId = null;
        }
        public Новый_заказ(int clientId, string clientFio) : this()
        {
            _clientId = clientId;

        }

        private void Новый_заказ_Load(object sender, EventArgs e)
        {
            label7.Text = User.FIO;


            for (int i = 100; i >= 1; i--)
            {
                domainUpDown1.Items.Add(i);
            }
            domainUpDown1.Text = "1";

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.Cursor = Cursors.Hand;
            pictureBox3.Cursor = Cursors.Hand;

            LoadProducts();
            SetupCartGrid();
            SetupDescriptionGrid();
            GenerateOrderNumber();
            CalculateTotals();
        }
        private void LoadProducts(string articleFilter = "")
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(Connection.connection))
                {
                    conn.Open();
                    string query = "SELECT id_product, article AS 'Артикул', name AS 'Название', price AS 'Цена', quantity AS 'На складе', description, fotos FROM products";

                    if (!string.IsNullOrWhiteSpace(articleFilter))
                    {
                        query += " WHERE article LIKE @article";
                    }

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (!string.IsNullOrWhiteSpace(articleFilter))
                    {
                        cmd.Parameters.AddWithValue("@article", "%" + articleFilter + "%");
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    dtProducts.Clear();
                    adapter.Fill(dtProducts);
                    dataGridView1.DataSource = dtProducts;

                    if (dataGridView1.Columns["id_product"] != null) dataGridView1.Columns["id_product"].Visible = false;
                    if (dataGridView1.Columns["description"] != null) dataGridView1.Columns["description"].Visible = false;
                    if (dataGridView1.Columns["fotos"] != null) dataGridView1.Columns["fotos"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки товаров: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void GenerateWordReceipt(int orderId)
        {
            Word.Application wordApp = null;
            Word.Document doc = null;

            try
            {
                wordApp = new Word.Application();
                doc = wordApp.Documents.Add();

                doc.Content.Font.Name = "Times New Roman";
                doc.Content.Font.Size = 12;

                Word.Paragraph titlePara = doc.Content.Paragraphs.Add();
                titlePara.Range.Text = $"ТОВАРНЫЙ ЧЕК № 000{orderId}";
                titlePara.Range.Font.Bold = 1;
                titlePara.Range.Font.Size = 16;
                titlePara.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                titlePara.Range.InsertParagraphAfter();

                Word.Paragraph infoPara = doc.Content.Paragraphs.Add();
                infoPara.Range.Font.Bold = 0;
                infoPara.Range.Font.Size = 12;
                infoPara.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                infoPara.Range.Text = $"Дата оформления: {dateTimePicker1.Value:dd.MM.yyyy HH:mm}\n" +
                                      $"Продавец: {User.FIO}\n" +
                                      $"------------------------------------------------------------";
                infoPara.Range.InsertParagraphAfter();

                int rowsCount = dtCart.Rows.Count + 1;
                Word.Table table = doc.Tables.Add(infoPara.Range, rowsCount, 5);
                table.Borders.Enable = 1;

                string[] headers = { "Артикул", "Наименование", "Цена (руб.)", "Кол-во", "Сумма (руб.)" };
                for (int col = 0; col < headers.Length; col++)
                {
                    var cell = table.Cell(1, col + 1);
                    cell.Range.Text = headers[col];
                    cell.Range.Font.Bold = 1;
                    cell.Shading.BackgroundPatternColor = Word.WdColor.wdColorGray15;
                }

                for (int i = 0; i < dtCart.Rows.Count; i++)
                {
                    DataRow row = dtCart.Rows[i];
                    table.Cell(i + 2, 1).Range.Text = row["Артикул"].ToString();
                    table.Cell(i + 2, 2).Range.Text = row["Название"].ToString();
                    table.Cell(i + 2, 3).Range.Text = $"{Convert.ToDecimal(row["Цена"]):F2}";
                    table.Cell(i + 2, 4).Range.Text = row["Количество"].ToString();
                    table.Cell(i + 2, 5).Range.Text = $"{Convert.ToDecimal(row["Сумма"]):F2}";
                }

                Word.Paragraph totalsPara = doc.Content.Paragraphs.Add();
                totalsPara.Range.InsertParagraphBefore();
                totalsPara.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight;
                totalsPara.Range.Font.Size = 12;
                totalsPara.Range.Text = $"Стоимость без скидки: {label11.Text}\n" +
                                        $"Скидка: {label14.Text}\n" +
                                        $"ИТОГО К ОПЛАТЕ: {label12.Text}";
                totalsPara.Range.InsertParagraphAfter();

                Word.Paragraph footerPara = doc.Content.Paragraphs.Add();
                footerPara.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                footerPara.Range.Font.Italic = 1;
                footerPara.Range.Text = "\nСпасибо за покупку!";

                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Receipts");
                Directory.CreateDirectory(folderPath);
                string filePath = Path.Combine(folderPath, $"Чек_заказа_{orderId}.docx");

                doc.SaveAs(filePath);
                wordApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Заказ сохранён, но не удалось сформировать чек Word:\n{ex.Message}",
                    "Ошибка Word", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void SetupCartGrid()
        {
            dtCart.Columns.Add("id_product", typeof(int));
            dtCart.Columns.Add("Артикул", typeof(string));
            dtCart.Columns.Add("Название", typeof(string));
            dtCart.Columns.Add("Цена", typeof(decimal));
            dtCart.Columns.Add("Количество", typeof(int));
            dtCart.Columns.Add("Сумма", typeof(decimal));

            dataGridView2.DataSource = dtCart;
            dataGridView2.Columns["id_product"].Visible = false;
        }
        private void SetupDescriptionGrid()
        {
            dataGridView3.ColumnCount = 1;
            dataGridView3.Columns[0].Name = "Описание товара";
            dataGridView3.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView3.RowHeadersVisible = false;
        }
        private void GenerateOrderNumber()
        {
            Random rnd = new Random();
            label15.Text = $"Номер заказа: 000{rnd.Next(100, 999)}";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(textBox2.Text.Trim());

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                dataGridView3.Rows.Clear();
                string desc = row.Cells["description"].Value?.ToString() ?? "Описание отсутствует";
                dataGridView3.Rows.Add(desc);

                pictureBox1.Image = Image.FromFile(@"./photos/" + row.Cells["fotos"].Value?.ToString() + ".png");

            }
        }
        private void LoadImageToPictureBox(string photo)
        {
            string path = @"./photos/" + photo + ".png";

            if (!string.IsNullOrWhiteSpace(photo) && File.Exists(path))
            {
                pictureBox1.Image = Image.FromFile(path);
            }
            else if (File.Exists(@"./photos/photos.png"))
            {
                pictureBox1.Image = Image.FromFile(@"./photos/photos.png");
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(domainUpDown1.Text, out int selectedQty) || selectedQty <= 0)
            {
                MessageBox.Show("Укажите корректное количество (больше 0)!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.CurrentRow;
            int idProduct = Convert.ToInt32(selectedRow.Cells["id_product"].Value);
            string article = selectedRow.Cells["Артикул"].Value.ToString();
            string name = selectedRow.Cells["Название"].Value.ToString();
            decimal price = Convert.ToDecimal(selectedRow.Cells["Цена"].Value);
            int stockQty = Convert.ToInt32(selectedRow.Cells["На складе"].Value);

            DataRow existingCartRow = null;
            foreach (DataRow r in dtCart.Rows)
            {
                if (Convert.ToInt32(r["id_product"]) == idProduct)
                {
                    existingCartRow = r;
                    break;
                }
            }

            int alreadyInCart = existingCartRow != null ? Convert.ToInt32(existingCartRow["Количество"]) : 0;

    
            if (selectedQty + alreadyInCart > stockQty)
            {
                MessageBox.Show($"Недостаточно товара на складе!\nДоступно: {stockQty} шт.\nУже в корзине: {alreadyInCart} шт.",
                    "Нехватка товара", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existingCartRow != null)
            {
                int newQty = alreadyInCart + selectedQty;
                existingCartRow["Количество"] = newQty;
                existingCartRow["Сумма"] = newQty * price;
            }
            else
            {
                dtCart.Rows.Add(idProduct, article, name, price, selectedQty, selectedQty * price);
            }

            domainUpDown1.Text = "1";
            CalculateTotals();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

            if (dataGridView2.CurrentRow == null)
            {
                MessageBox.Show("Выберите товар в корзине для удаления!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(domainUpDown1.Text, out int removeQty) || removeQty <= 0)
            {
                removeQty = 1;
            }

            int rowIndex = dataGridView2.CurrentRow.Index;
            DataRow cartRow = dtCart.Rows[rowIndex];

            int currentQty = Convert.ToInt32(cartRow["Количество"]);
            decimal price = Convert.ToDecimal(cartRow["Цена"]);

            if (removeQty >= currentQty)
            {
                dtCart.Rows.RemoveAt(rowIndex);
            }
            else
            {
                int newQty = currentQty - removeQty;
                cartRow["Количество"] = newQty;
                cartRow["Сумма"] = newQty * price;
            }

            domainUpDown1.Text = "1";
            CalculateTotals();
        }
        private void Discount_CheckedChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }
        private void CalculateTotals()
        {
            decimal subtotal = 0;
            foreach (DataRow row in dtCart.Rows)
            {
                subtotal += Convert.ToDecimal(row["Сумма"]);
            }
            decimal discountPercent = 0;
            if (radioButton1.Checked) discountPercent = 0.10m;      // Многодетные 10%
            else if (radioButton2.Checked) discountPercent = 0.15m; // Пенсионеры 15%
            else if (radioButton3.Checked) discountPercent = 0.20m; // Ветераны СВО 20%
            decimal discountAmount = subtotal * discountPercent;
            decimal total = subtotal - discountAmount;
            label11.Text = $"{subtotal:F2} руб.";
            label14.Text = $"{discountAmount:F2} руб. ({discountPercent * 100:0}%)";
            label12.Text = $"{total:F2} руб.";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dtCart.Rows.Count == 0)
            {
                MessageBox.Show("Корзина пуста! Добавьте товары перед оформлением.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string cleanText = new string(label12.Text.Where(c => char.IsDigit(c) || c == ',' || c == '.').ToArray())
                    .Trim('.')
                    .Replace('.', ',');

            if (!decimal.TryParse(cleanText, out decimal totalAmount))
            {
                MessageBox.Show($"Не удалось распознать сумму заказа из строки: '{label12.Text}'", "Ошибка формата", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(Connection.connection))
            {
                conn.Open();
                using (MySqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Добавляем сам заказ и получаем его ID
                        string insertOrderQuery = @"
                    INSERT INTO orders (id_client, id_user, id_status, order_date, total_cost) 
                    VALUES (@clientId, @userId, 3, @date, @total);
                    SELECT LAST_INSERT_ID();";

                        int newOrderId;
                        using (MySqlCommand orderCmd = new MySqlCommand(insertOrderQuery, conn, transaction))
                        {
                            orderCmd.Parameters.AddWithValue("@userId", User.id);
                            orderCmd.Parameters.AddWithValue("@clientId", _clientId);
                            orderCmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                            orderCmd.Parameters.AddWithValue("@total", totalAmount);

                            newOrderId = Convert.ToInt32(orderCmd.ExecuteScalar());
                        }

                        // 2. Готовим команды для состава заказа и обновления остатков
                        string insertItemQuery = @"
                    INSERT INTO ordercomposition (id_order, id_product, quantity, cost) 
                    VALUES (@orderId, @productId, @quantity, @cost);";

                        string updateStockQuery = "UPDATE products SET quantity = quantity - @qty WHERE id_product = @id AND quantity >= @qty";

                        using (MySqlCommand itemCmd = new MySqlCommand(insertItemQuery, conn, transaction))
                        using (MySqlCommand stockCmd = new MySqlCommand(updateStockQuery, conn, transaction))
                        {
                            itemCmd.Parameters.Add("@orderId", MySqlDbType.Int32);
                            itemCmd.Parameters.Add("@productId", MySqlDbType.Int32);
                            itemCmd.Parameters.Add("@quantity", MySqlDbType.Int32);
                            itemCmd.Parameters.Add("@cost", MySqlDbType.Decimal);

                            stockCmd.Parameters.Add("@qty", MySqlDbType.Int32);
                            stockCmd.Parameters.Add("@id", MySqlDbType.Int32);

                            foreach (DataRow row in dtCart.Rows)
                            {
                                int idProduct = Convert.ToInt32(row["id_product"]);
                                int qtyBought = Convert.ToInt32(row["Количество"]);

                                // Убедитесь, что название столбца с ценой/стоимостью совпадает с вашим dtCart (например, "Цена" или "Стоимость")
                                decimal itemCost = Convert.ToDecimal(row["Цена"]);

                                // Запись товара в состав заказа (ordercomposition)
                                itemCmd.Parameters["@orderId"].Value = newOrderId;
                                itemCmd.Parameters["@productId"].Value = idProduct;
                                itemCmd.Parameters["@quantity"].Value = qtyBought;
                                itemCmd.Parameters["@cost"].Value = itemCost;
                                itemCmd.ExecuteNonQuery();

                                // Списание товара со склада (products)
                                stockCmd.Parameters["@qty"].Value = qtyBought;
                                stockCmd.Parameters["@id"].Value = idProduct;

                                int affected = stockCmd.ExecuteNonQuery();
                                if (affected == 0)
                                {
                                    throw new Exception($"Товара '{row["Название"]}' недостаточно на складе для завершения заказа.");
                                }
                            }
                        }

                        transaction.Commit();

                        GenerateWordReceipt(newOrderId);

                        MessageBox.Show($"Заказ №{newOrderId} успешно оформлен!\nДата: {dateTimePicker1.Value.ToShortDateString()}\nК оплате: {label12.Text}",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearOrder();
                        LoadProducts();
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackEx)
                        {
                            MessageBox.Show($"Ошибка при откате транзакции: {rollbackEx.Message}", "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }

                        MessageBox.Show($"Не удалось оформить заказ:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearOrder();
        }
        private void ClearOrder()
        {
            dtCart.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            domainUpDown1.Text = "1";
            pictureBox1.Image = null;
            dataGridView3.Rows.Clear();
            GenerateOrderNumber();
            CalculateTotals();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;

            CalculateTotals(); // Пересчитываем сумму без скидки
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
    }
}
