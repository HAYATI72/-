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
    public partial class Ингредиенты__Менеджер_ : Form
    {
        public Ингредиенты__Менеджер_()
        {
            InitializeComponent();
        }

        // переход на главную форму: Менеджер
        private void назад_Click(object sender, EventArgs e)
        {
            Менеджер m = new Менеджер();
            this.Hide();
            m.ShowDialog();
        }

        private void добавить_Click(object sender, EventArgs e)
        {

            Добавить_Менеджер p = new Добавить_Менеджер();
            p.ShowDialog();
        }
    }
}
