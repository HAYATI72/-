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
    public partial class Официант : Form
    {
        public Официант()
        {
            InitializeComponent();
        }

        // Открытие формы: Заказы
        private void button1_Click(object sender, EventArgs e)
        {
            Заказы p = new Заказы();
            this.Hide();
            p.ShowDialog();
        }

        // Открытие формы: Оформление заказов
        private void button5_Click(object sender, EventArgs e)
        {
            Оформление_заказов p = new Оформление_заказов();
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
