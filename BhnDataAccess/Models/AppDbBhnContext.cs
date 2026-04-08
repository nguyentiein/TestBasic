using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BhnDataAccess.Models
{
    public class AppDbBhnContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public AppDbBhnContext() { }
        
        public AppDbBhnContext(DbContextOptions<DbContext> options) : base(options) { }
        
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
            IConfigurationRoot configuration = builder.Build();
            optionsBuilder.UseSqlServer("Server=TIEN\\SQLEXPRESS;Database=BHN;User Id=sa;Password=123456;TrustServerCertificate=True");
        }
        public DbSet<Category> Category { get; set; }
    
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
        }
    }
}
