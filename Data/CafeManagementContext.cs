using Microsoft.EntityFrameworkCore;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext
{
    public class CafeManagementContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Client> Clients => Set<Client>();
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Menu> Menu => Set<Menu>();
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<User> Users => Set<User>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=CafeManagementDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
