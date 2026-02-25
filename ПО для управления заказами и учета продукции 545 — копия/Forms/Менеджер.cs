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
    public partial class Менеджер : Form
    {
        public Менеджер()
        {
            InitializeComponent();
        }

        // Открытие формы: Статистика продаж
        private void stat_Click(object sender, EventArgs e)
        {
            Статистика_продаж p = new Статистика_продаж();
            this.Hide();
            p.ShowDialog();
        }

        // Открытие формы: Отчеты
        private void otchot_Click(object sender, EventArgs e)
        {
            Отчеты p = new Отчеты();
            this.Hide();
            p.ShowDialog();
        }

        // Выход из приложения
        private void Close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Открытие формы: Ингредиенты
        private void ингредиенты_Click(object sender, EventArgs e)
        {
            Ингредиенты__Менеджер_ i = new Ингредиенты__Менеджер_();
            this.Hide();
            i.ShowDialog();
        }
    }
}
