using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        }

        // === Категории ===
        public void AddCategory(Category category)
        {
            _context.Categorys.Add(category);
            _context.SaveChanges();
        }

        public List<Category> GetAllCategorys()
        {
            return _context.Categorys.ToList();
        }

        public List<Category> GetAvailableCategorys()
        {
            return _context.Categorys.ToList();
        }

        public Category GetCategoryById(int id)
        {
            return _context.Categorys.Find(id);
        }

        public void UpdateCategory(Category category)
        {
            _context.Categorys.Update(category);
            _context.SaveChanges();
        }

        public void DeleteCategory(int id)
        {
            var category = _context.Categorys.Find(id);
            if (category != null)
            {
                _context.Categorys.Remove(category);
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

        public Client GetClientById(int id)
        {
            return _context.Clients.Find(id);
        }

        // === Заказы ===
        public bool IssueOrder(int OrderId, int ClientId)
        {
            var order = _context.Clients.Find(OrderId);
            var client = _context.Clients.Find(ClientId);

            if (order == null || client == null)
                return false;

            // Создаем запись о выдаче
            var order2 = new Order
            {
                OrderId = OrderId,
                ClientId = ClientId,
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order2);
            _context.SaveChanges();
            return true;
        }

        public List<Order> GetActiveOrders()
        {
            return _context.Orders
                .Include(o => o.OrderId)
                .Include(o => o.Client)
                .ToList();
        }

        //public List<Order> GetOverdueOrders()
        //{
        //    return _context.Orders
        //        .Include(o => o.OrderId)
        //        .Include(o => o.Client)
        //        .ToList();
        //}

        // === ПОЛЬЗОВАТЕЛИ ===
        public bool ValidateUser(string username, string password)
        {
            var user = _context.Users
                .FirstOrDefault(u => u.Username == username && u.Password == password);
            return user != null;
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}