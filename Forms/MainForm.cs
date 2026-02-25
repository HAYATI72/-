using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ПО_для_управления_заказами_и_учета_продукции.DbContext;
using ПО_для_управления_заказами_и_учета_продукции.Repository;

namespace ПО_для_управления_заказами_и_учета_продукции.Forms
{
    public partial class MainForm : Form
    {
        private CafeRepository db = new CafeRepository();

        public MainForm()
        {
            InitializeComponent();

            db = new CafeRepository();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnTestConnection_Click(object sender, EventArgs e)
        {
           
                try
                {
                    using (var db = new CafeManagementContext())
                    {
                        if (db.Database.CanConnect())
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
        }

        private void btnShowData_Click(object sender, EventArgs e)
        {
            ShowDataForm dataForm = new ShowDataForm();
            dataForm.Show();
        }
    }
}
