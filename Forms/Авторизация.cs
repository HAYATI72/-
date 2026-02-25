using ПО_для_управления_заказами_и_учета_продукции.Repository;

namespace ПО_для_управления_заказами_и_учета_продукции
{
    public partial class Авторизация : Form
    {
        private readonly CafeRepository _repository = new CafeRepository();

        public Авторизация()
        {
            InitializeComponent();
        }

        // Открытие формы при конкретном логине и пароле
        private void Vxod_Click(object sender, EventArgs e)
        {
            var username = login.Text.Trim();
            var userPassword = password.Text;

            if (!_repository.ValidateUser(username, userPassword))
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form? targetForm = username.ToLowerInvariant() switch
            {
                "директор" => new Директор(),
                "менеджер" => new Менеджер(),
                "официант" => new Официант(),
                "повар" => new Повар(),
                _ => null
            };

            if (targetForm == null)
            {
                MessageBox.Show("Роль пользователя не поддерживается в интерфейсе.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Hide();
            targetForm.ShowDialog();
            Show();
        }

        // Выход из приложения
        private void Vixod_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _repository.Dispose();
            base.OnFormClosed(e);
        }
    }
}
