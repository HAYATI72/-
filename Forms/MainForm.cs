using ПО_для_управления_заказами_и_учета_продукции.DbContext;
using ПО_для_управления_заказами_и_учета_продукции.Repository;

namespace ПО_для_управления_заказами_и_учета_продукции.Forms
{
    public partial class MainForm : Form
    {
        private readonly CafeRepository db = new CafeRepository();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
            try
            {
                using (var dbContext = new CafeManagementContext())
                {
                    if (dbContext.Database.CanConnect())
                        MessageBox.Show("Подключение к базе есть");
                    else
                        MessageBox.Show("Сервер найден, но база отсутствует");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения: " + ex.Message);
            }
        }

        private void btnCreateDatabase_Click(object sender, EventArgs e)
        {
            db.CreateDatabase();
            MessageBox.Show("База данных создана или уже существует.");
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            ShowDataForm dataForm = new ShowDataForm();
            dataForm.Show();
        }
    }
}
