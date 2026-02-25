using Microsoft.Data.SqlClient;
using System.Data;

namespace ПО_для_управления_заказами_и_учета_продукции.Forms
{
    public partial class ShowDataForm : Form
    {
        private readonly string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=CafeManagementDB;Integrated Security=True;TrustServerCertificate=True";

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

                    string query = @"
                        SELECT c.ClientId,
                               c.Name,
                               c.Surname,
                               c.Phone,
                               c.Email,
                               c.Registration_Date,
                               c.Status,
                               o.OrderId
                        FROM Clients c
                        LEFT JOIN Orders o ON c.ClientId = o.ClientId";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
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
