using Microsoft.EntityFrameworkCore;
using ПО_для_управления_заказами_и_учета_продукции.DbContext;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.Repository
{
    public class CafeRepository : IDisposable
    {
        private readonly SimpleDbContext _context;

        public CafeRepository()
        {
            _context = new SimpleDbContext();
        }

        public void CreateDatabase()
        {
            _context.Database.EnsureCreated();
            SeedInitialData();
        }

        private void SeedInitialData()
        {
            if (!_context.Categories.Any())
            {
                _context.Categories.AddRange(
                    new Category { CategoryName = "Первое" },
                    new Category { CategoryName = "Завтраки" },
                    new Category { CategoryName = "Выпечка" },
                    new Category { CategoryName = "Десерты" },
                    new Category { CategoryName = "Кофе" },
                    new Category { CategoryName = "Чай" },
                    new Category { CategoryName = "Холодные напитки" }
                );
            }

            if (!_context.Users.Any())
            {
                _context.Users.AddRange(
                    new User { Username = "Директор", Password = "1234", Role = "Директор" },
                    new User { Username = "Официант", Password = "1234", Role = "Официант" },
                    new User { Username = "Повар", Password = "1234", Role = "Повар" },
                    new User { Username = "Менеджер", Password = "1234", Role = "Менеджер" }
                );
            }

            _context.SaveChanges();
        }

        // === Категории ===
        public void AddCategory(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();
        }

        public List<Category> GetAllCategories()
        {
            return _context.Categories.ToList();
        }

        public List<Category> GetAvailableCategories()
        {
            return _context.Categories.ToList();
        }

        public Category? GetCategoryById(int id)
        {
            return _context.Categories.Find(id);
        }

        public void UpdateCategory(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
        }

        // === Клиенты ===
        public void AddClient(Client client)
        {
            client.Registration_Date = DateTime.Now;
            _context.Clients.Add(client);
            _context.SaveChanges();
        }

        public List<Client> GetAllClients()
        {
            return _context.Clients.ToList();
        }

        public Client? GetClientById(int id)
        {
            return _context.Clients.Find(id);
        }

        // === Заказы ===
        public bool IssueOrder(int orderId, int clientId)
        {
            var client = _context.Clients.Find(clientId);
            if (client == null)
                return false;

            var order = new Order
            {
                // orderId оставлен в сигнатуре для обратной совместимости,
                // фактический ключ генерируется БД (IDENTITY).
                ClientId = clientId,
                OrderDate = DateTime.Now,
                Status = "Создан",
                Notes = string.Empty,
                TotalAmount = 0
            };

            _context.Orders.Add(order);
            _context.SaveChanges();
            return true;
        }

        public List<Order> GetActiveOrders()
        {
            return _context.Orders
                .Include(o => o.Client)
                .ToList();
        }

        // === ПОЛЬЗОВАТЕЛИ ===
        public bool ValidateUser(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username.ToLower() == username.ToLower() && u.Password == password);
            return user != null;
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
