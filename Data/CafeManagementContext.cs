using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ПО_для_управления_заказами_и_учета_продукции.Modules;

namespace ПО_для_управления_заказами_и_учета_продукции.DbContext
{
    public class CafeManagementContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public DbSet<Category> Categorys { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Employee> Employee { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<Order> Orders  { get; set; }
        public DbSet<OrderItem> OrderItem { get; set; }
        public DbSet<User> Users { get; set; }

        //public CafeManagementContext() : base("name=DefaultConnection") { }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=(localdb)\mssqllocaldb;Database=CafeManagementDB; Trusted_Connection=True;");
        }
    }
}
