using Microsoft.EntityFrameworkCore;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext
{
    public class SimpleDbContext : Microsoft.EntityFrameworkCore.DbContext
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasKey(c => c.CategoryId);
            modelBuilder.Entity<Client>().HasKey(c => c.ClientId);
            modelBuilder.Entity<Employee>().HasKey(e => e.EmployeeId);
            modelBuilder.Entity<Menu>().HasKey(m => m.ProductId);
            modelBuilder.Entity<Order>().HasKey(o => o.OrderId);
            modelBuilder.Entity<OrderItem>().HasKey(oi => oi.OrderItemId);
            modelBuilder.Entity<User>().HasKey(u => u.Id);

            modelBuilder.Entity<Category>().Property(c => c.CategoryName).IsRequired().HasMaxLength(200);
            modelBuilder.Entity<Client>().Property(c => c.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Client>().Property(c => c.Phone).HasMaxLength(20);
            modelBuilder.Entity<Employee>().Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Menu>().Property(m => m.Name).IsRequired().HasMaxLength(100);
            modelBuilder.Entity<Order>().Property(o => o.Status).HasMaxLength(50);
            modelBuilder.Entity<User>().Property(u => u.Username).IsRequired().HasMaxLength(100);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.Client)
                .WithMany()
                .HasForeignKey(o => o.ClientId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
