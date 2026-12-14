using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace уп.New
{
    public static class Execution
    {
        public static void ExecuteQuery(string query, string connection)
        {
            using (MySqlConnection con = new MySqlConnection(connection))
            {
                con.Open();
                using (MySqlCommand command = new MySqlCommand(query, con))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
        public static void FillDataGridView(string query, string connection, DataGridView dgv)
        {
            using (MySqlConnection con = new MySqlConnection(connection))
            {
                con.Open();

                using (MySqlCommand command = new MySqlCommand(query, con))
                {
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        dgv.DataSource = dataTable;
                    }
                }
            }
        }
        public static void FillComboBox(string query, string fieldName, string connectionString, ComboBox comboBox)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            comboBox.Items.Add(reader[fieldName].ToString());
                        }
                    }
                }
            }
        }
        public static string ExecuteScalarQuery(string query, string connectionString, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);

                    object result = command.ExecuteScalar();
                    return result?.ToString() ?? "";
                }
            }
        }
    }
}
