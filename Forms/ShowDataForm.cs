using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ПО_для_управления_заказами_и_учета_продукции.Forms
{
    public partial class ShowDataForm : Form
    {
        private string connectionString = @"Data Source=. \SQLEXPRESS;Initial Catalog=CafeManagementDB;Integrated Security=True";

        public ShowDataForm()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Загрузка данных клиента
                    string querry = @"
                        SELECT с.ClientId, c.Name, c.Surname, c. Phone, c.Email, c.Registration_Date, c.Status, o.ClientId as Order
                        FROM Clients c
                        LEFT JOIN Categories o ON c.OrderId = o.ClientId";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(querry, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowDataForm_Load(object sender, EventArgs e)
        {

        }
    }
}
