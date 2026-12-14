using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using уп.New;
using уп.Tovaroved;
using Excel = Microsoft.Office.Interop.Excel;

namespace уп
{
    public partial class Учёт_заказов : Form
    {
        private int currentPage = 1;
        private int pageSize = 15;
        private int totalRecords = 0;
        private int totalPages = 1;
        private bool isResetting = false; 

        public Учёт_заказов()
        {
            InitializeComponent();
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;

            radioButton1.CheckedChanged += radioButton_CheckedChanged;
            radioButton2.CheckedChanged += radioButton_CheckedChanged;
        }


        private void Учёт_заказов_Load(object sender, EventArgs e)
        {
            label7.Text = User.FIO;
            ResetFiltersAndLoad(); 
        }

        private void ResetFiltersAndLoad()
        {
            isResetting = true; 

            comboBox2.SelectedIndex = 0; 
            textBox2.Clear();
            dateTimePicker1.Value = new DateTime(2020, 1, 1); 
            dateTimePicker2.Value = DateTime.Now;              
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            currentPage = 1;

            isResetting = false; 

            fillDataGridView(); 
        }
        private string BuildWhereClause()
        {
            string whereClause = " WHERE 1=1 ";

            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                whereClause += " AND id_order LIKE @search ";
            }

            whereClause += " AND DATE(order_date) BETWEEN @dateFrom AND @dateTo ";

            if (radioButton1.Checked)
            {
                whereClause += " AND id_status = '1' ";
            }
            else if (radioButton2.Checked)
            {
                whereClause += " AND id_status = '2' ";
            }

            return whereClause;
        }

        private string BuildOrderByClause()
        {
            if (comboBox2.SelectedIndex == 2)
            {
                return " ORDER BY total_cost DESC ";
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                return " ORDER BY total_cost ASC ";
            }
            return " ORDER BY id_order ASC ";
        }

        private void fillDataGridView()
        {
            if (isResetting) return;

            try
            {
                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    string whereClause = " WHERE 1=1 ";

                    if (!string.IsNullOrWhiteSpace(textBox2.Text))
                    {
                        whereClause += " AND id_order LIKE @search ";
                    }

                    whereClause += " AND DATE(order_date) BETWEEN @dateFrom AND @dateTo ";

                    if (radioButton1.Checked)
                    {
                        whereClause += " AND id_status = '1' ";
                    }
                    else if (radioButton2.Checked)
                    {
                        whereClause += " AND id_status = '2' ";
                    }

                    string countQuery = "SELECT COUNT(*), IFNULL(SUM(total_cost), 0) FROM orders " + whereClause;
                    using (MySqlCommand countCmd = new MySqlCommand(countQuery, con))
                    {
                        AddFilterParameters(countCmd);
                        using (MySqlDataReader reader = countCmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalRecords = Convert.ToInt32(reader[0]);
                                decimal totalSum = Convert.ToDecimal(reader[1]);

                                label11.Text = $"Количество записей: {totalRecords}";
                                label12.Text = $"Сумма заказов: {totalSum:N2} руб.";
                            }
                        }
                    }

                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                    if (totalPages == 0) totalPages = 1;
                    if (currentPage > totalPages) currentPage = totalPages;

                    string orderByClause = " ORDER BY id_order ASC "; // По умолчанию
                    if (comboBox2.SelectedIndex == 2)
                    {
                        orderByClause = " ORDER BY total_cost DESC "; // По убыванию цены
                    }
                    else if (comboBox2.SelectedIndex == 1)
                    {
                        orderByClause = " ORDER BY total_cost ASC ";  // По возрастанию цены
                    }

                    int offset = (currentPage - 1) * pageSize;
                    string dataQuery = $@"
                        SELECT 
                            id_order AS `Номер заказа`,
                            order_date AS `Дата`,
                            total_cost AS `Сумма`,
                            id_status AS `Статус`
                        FROM orders 
                        {whereClause} 
                        {orderByClause} 
                        LIMIT @limit OFFSET @offset";

                    using (MySqlCommand dataCmd = new MySqlCommand(dataQuery, con))
                    {
                        AddFilterParameters(dataCmd);
                        dataCmd.Parameters.AddWithValue("@limit", pageSize);
                        dataCmd.Parameters.AddWithValue("@offset", offset);

                        MySqlDataAdapter adapter = new MySqlDataAdapter(dataCmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }

                    UpdatePaginationUI();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки заказов: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddFilterParameters(MySqlCommand cmd)
        {
            if (!string.IsNullOrWhiteSpace(textBox2.Text))
            {
                cmd.Parameters.AddWithValue("@search", "%" + textBox2.Text.Trim() + "%");
            }
            cmd.Parameters.AddWithValue("@dateFrom", dateTimePicker1.Value.ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@dateTo", dateTimePicker2.Value.ToString("yyyy-MM-dd"));
        }

        private void UpdatePaginationUI()
        {
            label6.Text = $"{currentPage} / {totalPages}";
            button1.Enabled = currentPage > 1;
            button2.Enabled = currentPage < totalPages;
        }

        // Кнопка "В меню"
        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Кнопка "Назад" (пагинация)
        private void button1_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                fillDataGridView();
            }
        }

        // Кнопка "Вперед" (пагинация)
        private void button2_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                fillDataGridView();
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isResetting) return;
            currentPage = 1;
            fillDataGridView();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (isResetting) return;
            currentPage = 1;
            fillDataGridView();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            if (isResetting) return;
            currentPage = 1;
            fillDataGridView();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            if (isResetting) return;
            currentPage = 1;
            fillDataGridView();
        }

        // Общий обработчик для radioButton1 и radioButton2
        private void radioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (isResetting) return;
            RadioButton rb = sender as RadioButton;
            if (rb != null && rb.Checked)
            {
                currentPage = 1;
                fillDataGridView();
            }
        }

        // Покраска ячеек статуса
        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Value == null)
                return;

            if (!dataGridView1.Columns.Contains("Статус"))
                return;

            if (e.ColumnIndex != dataGridView1.Columns["Статус"].Index)
                return;

            if (!int.TryParse(e.Value.ToString(), out int status))
                return;

            e.CellStyle.BackColor = Color.White;
            e.CellStyle.ForeColor = Color.Black;

            if (status == 2)
            {
                e.CellStyle.BackColor = Color.LightGreen;
                e.CellStyle.ForeColor = Color.DarkGreen;
            }
            else if (status == 1)
            {
                e.CellStyle.BackColor = Color.LightCoral;
                e.CellStyle.ForeColor = Color.DarkRed;
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите заказ из списка!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int orderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Номер заказа"].Value);

            Просмотр_Корзины pk = new Просмотр_Корзины(orderId);
            pk.StatusUpdated += () => fillDataGridView();

            pk.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ResetFiltersAndLoad();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int? selectedOrderId = null;
                if (dataGridView1.CurrentRow != null && dataGridView1.CurrentRow.Cells["Номер заказа"].Value != null)
                {
                    selectedOrderId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Номер заказа"].Value);
                }

                DataTable filteredOrders = new DataTable();
                DataTable selectedOrderItems = new DataTable();

                using (MySqlConnection con = new MySqlConnection(Connection.connection))
                {
                    con.Open();

                    // 1. Выгружаем все заказы с учетом текущих фильтров и сортировки
                    string whereClause = BuildWhereClause();
                    string orderByClause = BuildOrderByClause();

                    string reportQuery = $@"
                        SELECT 
                            id_order AS `Номер заказа`,
                            order_date AS `Дата`,
                            total_cost AS `Сумма`,
                            id_status AS `Статус`
                        FROM orders 
                        {whereClause} 
                        {orderByClause}";

                    using (MySqlCommand cmd = new MySqlCommand(reportQuery, con))
                    {
                        AddFilterParameters(cmd);
                        using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                        {
                            da.Fill(filteredOrders);
                        }
                    }

                    // 2. Если в таблице выбран конкретный заказ, загружаем его состав
                    if (selectedOrderId.HasValue)
                    {
                        string itemsQuery = @"
                            SELECT 
                                p.article AS 'Артикул',
                                p.name AS 'Название товара',
                                oc.quantity AS 'Количество',
                                oc.cost AS 'Цена',
                                (oc.quantity * oc.cost) AS 'Сумма'
                            FROM ordercomposition oc
                            INNER JOIN products p ON oc.id_product = p.id_product
                            WHERE oc.id_order = @orderId;";

                        using (MySqlCommand itemCmd = new MySqlCommand(itemsQuery, con))
                        {
                            itemCmd.Parameters.AddWithValue("@orderId", selectedOrderId.Value);
                            using (MySqlDataAdapter da = new MySqlDataAdapter(itemCmd))
                            {
                                da.Fill(selectedOrderItems);
                            }
                        }
                    }
                }

                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add();
                Excel.Worksheet sheet = (Excel.Worksheet)workbook.ActiveSheet;
                sheet.Name = "Отчет по заказам";

                // Заголовок и параметры активного фильтра
                sheet.Cells[1, 1] = "Отчет по заказам";
                sheet.Range["A1:D1"].Merge();
                sheet.Range["A1"].Font.Size = 14;
                sheet.Range["A1"].Font.Bold = true;

                string statusFilterText = radioButton1.Checked ? "Статус 1" : (radioButton2.Checked ? "Статус 2" : "Все статусы");
                sheet.Cells[2, 1] = $"Период: с {dateTimePicker1.Value:dd.MM.yyyy} по {dateTimePicker2.Value:dd.MM.yyyy} | Фильтр: {statusFilterText}";
                sheet.Cells[3, 1] = $"Сформировал: {User.FIO}";

                int currentRow = 5;

                // Блок 1: Таблица отфильтрованных заказов
                for (int col = 0; col < filteredOrders.Columns.Count; col++)
                {
                    sheet.Cells[currentRow, col + 1] = filteredOrders.Columns[col].ColumnName;
                }

                Excel.Range ordersHeader = sheet.Range[sheet.Cells[currentRow, 1], sheet.Cells[currentRow, filteredOrders.Columns.Count]];
                ordersHeader.Font.Bold = true;
                ordersHeader.Interior.Color = ColorTranslator.ToOle(Color.LightGray);
                ordersHeader.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                decimal grandTotal = 0;
                for (int row = 0; row < filteredOrders.Rows.Count; row++)
                {
                    int excelRow = currentRow + 1 + row;
                    int rowOrderId = Convert.ToInt32(filteredOrders.Rows[row]["Номер заказа"]);
                    grandTotal += Convert.ToDecimal(filteredOrders.Rows[row]["Сумма"]);

                    for (int col = 0; col < filteredOrders.Columns.Count; col++)
                    {
                        object val = filteredOrders.Rows[row][col];
                        if (filteredOrders.Columns[col].ColumnName == "Дата" && DateTime.TryParse(val.ToString(), out DateTime dt))
                        {
                            sheet.Cells[excelRow, col + 1] = dt.ToShortDateString();
                        }
                        else
                        {
                            sheet.Cells[excelRow, col + 1] = val;
                        }
                    }

                    // Выделяем строку, если этот заказ был выбран в DataGridView
                    if (selectedOrderId.HasValue && rowOrderId == selectedOrderId.Value)
                    {
                        Excel.Range selectedRowRange = sheet.Range[sheet.Cells[excelRow, 1], sheet.Cells[excelRow, filteredOrders.Columns.Count]];
                        selectedRowRange.Interior.Color = ColorTranslator.ToOle(Color.LightYellow);
                        selectedRowRange.Font.Bold = true;
                    }
                }

                if (filteredOrders.Rows.Count > 0)
                {
                    Excel.Range ordersRange = sheet.Range[
                        sheet.Cells[currentRow + 1, 1],
                        sheet.Cells[currentRow + filteredOrders.Rows.Count, filteredOrders.Columns.Count]
                    ];
                    ordersRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }

                currentRow += filteredOrders.Rows.Count + 2;
                sheet.Cells[currentRow, 1] = $"Всего заказов по фильтру: {filteredOrders.Rows.Count}";
                sheet.Cells[currentRow, 1].Font.Bold = true;
                sheet.Cells[currentRow, 3] = $"{grandTotal:N2} руб.";
                sheet.Cells[currentRow, 3].Font.Bold = true;

                // Блок 2: Состав выбранного заказа (если заказ был выбран кликом в таблице)
                if (selectedOrderId.HasValue && selectedOrderItems.Rows.Count > 0)
                {
                    currentRow += 3;
                    sheet.Cells[currentRow, 1] = $"Состав выбранного заказа № {selectedOrderId.Value}";
                    sheet.Cells[currentRow, 1].Font.Size = 12;
                    sheet.Cells[currentRow, 1].Font.Bold = true;

                    currentRow += 1;
                    for (int col = 0; col < selectedOrderItems.Columns.Count; col++)
                    {
                        sheet.Cells[currentRow, col + 1] = selectedOrderItems.Columns[col].ColumnName;
                    }

                    Excel.Range itemsHeader = sheet.Range[sheet.Cells[currentRow, 1], sheet.Cells[currentRow, selectedOrderItems.Columns.Count]];
                    itemsHeader.Font.Bold = true;
                    itemsHeader.Interior.Color = ColorTranslator.ToOle(Color.LightSteelBlue);
                    itemsHeader.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;

                    for (int row = 0; row < selectedOrderItems.Rows.Count; row++)
                    {
                        for (int col = 0; col < selectedOrderItems.Columns.Count; col++)
                        {
                            sheet.Cells[currentRow + 1 + row, col + 1] = selectedOrderItems.Rows[row][col];
                        }
                    }

                    Excel.Range itemsRange = sheet.Range[
                        sheet.Cells[currentRow + 1, 1],
                        sheet.Cells[currentRow + selectedOrderItems.Rows.Count, selectedOrderItems.Columns.Count]
                    ];
                    itemsRange.Borders.LineStyle = Excel.XlLineStyle.xlContinuous;
                }
                sheet.Columns.AutoFit();

                string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
                Directory.CreateDirectory(folderPath);

                string fileName = $"Отчет_по_заказам_{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.xlsx";
                string filePath = Path.Combine(folderPath, fileName);

                excelApp.DisplayAlerts = false;
                workbook.SaveAs(filePath);
                excelApp.DisplayAlerts = true;

                excelApp.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при формировании отчета в Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            ControlVvod.ControlVvodNum(sender, e);
        }
    }
}
