using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ПО_для_управления_заказами_и_учета_продукции.Modules
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Role { get; set; } // "admin", ""

        // Связь один-ко-многим (один пользователь - много заказов)
        public ICollection<Order> Orders { get; set; }

        // Связь один-к-одному
        public UserProfile Profile { get; set; }
    }

    public class UserProfile
    {
        public int Id { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }

        // Внешний ключ
        public int UserId { get; set; }

        // Навигационное свойство
        public User User { get; set; }
    }

    public class Orders
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }

        // Внешний ключ
        public int UserId { get; set; }

        // Навигационное свойство
        public User User { get; set; }

        // Связь многие-ко-многим через промежуточную таблицу
        public ICollection<OrderProduct> OrderProducts { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // Связь многие-ко-многим
        public ICollection<OrderProduct> OrderProducts { get; set; }

        // Связь один-ко-многим (категория)
        public int? CategoryId { get; set; }
        public Category Category { get; set; }
    }

    // Промежуточная таблица для связи многие-ко-многим
    public class OrderProduct
    {
        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int Quantity { get; set; }
    }

    public class Categorys
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Иерархическая связь (самореференс)
        public int? ParentCategoryId { get; set; }
        public Category ParentCategory { get; set; }
        public ICollection<Category> SubCategories { get; set; }

        // Продукты в категории
        public ICollection<Product> Products { get; set; }
    }
}
