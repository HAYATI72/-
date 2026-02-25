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
    public partial class Отчеты : Form
    {
        public Отчеты()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Менеджер p = new Менеджер();
            this.Hide();
            p.ShowDialog();
        }
    }
}
