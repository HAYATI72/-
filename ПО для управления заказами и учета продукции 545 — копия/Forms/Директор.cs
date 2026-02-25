using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ПО_для_управления_заказами_и_учета_продукции
{
    public partial class Директор : Form
    {
        public Директор()
        {
            InitializeComponent();
        }

        // Открытие формы: История заказов
        private void istor_Click(object sender, EventArgs e)
        {
            История_заказов i = new История_заказов();
            this.Hide();
            i.ShowDialog();
        }

        // Открытие формы: Просмотр отчетов
        private void prosmotr_Click(object sender, EventArgs e)
        {
            Отчеты__Директор_ p = new Отчеты__Директор_();
            this.Hide();
            p.ShowDialog();
        }

        // Открытие формы: Склад
        private void sclad_Click(object sender, EventArgs e)
        {
            Склад p = new Склад();
            this.Hide();
            p.ShowDialog();
        }

        // Выход из приложения
        private void Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
