namespace ПО_для_управления_заказами_и_учета_продукции
{
    public partial class Авторизация : Form
    {
        public Авторизация()
        {
            InitializeComponent();

        }

        // Открытие формы при конкретном логине и пароле
        private void Vxod_Click(object sender, EventArgs e)
        {
            if (login.Text == "Директор" && password.Text == "1234")
            {
                Директор d = new Директор();
                this.Hide();
                d.ShowDialog();
            }
            else if (login.Text == "Менеджер" && password.Text == "1234")
            {
                Менеджер m = new Менеджер();
                this.Hide();
                m.ShowDialog();
            }
            else if (login.Text == "Официант" && password.Text == "1234")
            {
                Официант o = new Официант();
                this.Hide();
                o.ShowDialog();
            }
            else if (login.Text == "Повар" && password.Text == "1234")
            {
                Повар p = new Повар();
                this.Hide();
                p.ShowDialog();
            }
            else if (login.Text == "директор" && password.Text == "1234")
            {
                Директор d = new Директор();
                this.Hide();
                d.ShowDialog();
            }
            else if (login.Text == "менеджер" && password.Text == "1234")
            {
                Менеджер m = new Менеджер();
                this.Hide();
                m.ShowDialog();
            }
            else if (login.Text == "официант" && password.Text == "1234")
            {
                Официант o = new Официант();
                this.Hide();
                o.ShowDialog();
            }
            else if (login.Text == "повар" && password.Text == "1234")
            {
                Повар p = new Повар();
                this.Hide();
                p.ShowDialog();
            }
        }

        // Выход из приложения
        private void Vixod_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
