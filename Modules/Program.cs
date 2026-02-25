using ПО_для_управления_заказами_и_учета_продукции.Repository;

namespace ПО_для_управления_заказами_и_учета_продукции.Modules
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var db = new CafeRepository())
            {
                db.CreateDatabase();
            }

            Application.Run(new Авторизация());
        }
    }
}
