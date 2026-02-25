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
    public partial class Оформление_заказов : Form
    {
        public Оформление_заказов()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, EventArgs e)
        {
            Официант p = new Официант();
            this.Hide();
            p.ShowDialog();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
        }
    }
}
