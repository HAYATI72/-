using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext // DbConnect
{
    public class SimpleDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Category> Categorys { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer
           ( 
            @"Server=(localdb)\mssqllocaldb;Database=CafeManagementDB; Trusted_Connection=True;"
           );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Простая конфигурация без сложных индексов
            modelBuilder.Entity<Category>()
                .Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(200);

            modelBuilder.Entity<Client>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Employee>()
                .Property(e => e.FirstName)
                .IsRequired();

            modelBuilder.Entity<Menu>()
                .Property(m => m.Name)
                .IsRequired();

            modelBuilder.Entity<Order>()
              .Property(o => o.ClientId)
              .IsRequired();

            modelBuilder.Entity<OrderItem>()
             .Property(o => o.OrderId)
             .IsRequired();

            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .IsRequired();
        }
    }
}
