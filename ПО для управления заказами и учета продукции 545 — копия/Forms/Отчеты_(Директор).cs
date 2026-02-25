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
    public partial class Отчеты__Директор_ : Form
    {
        public Отчеты__Директор_()
        {
            InitializeComponent();
        }

        private void Vxod_Click(object sender, EventArgs e)
        {
            Директор й = new Директор();
            this.Hide();
            й.ShowDialog();

        }
    }
}
