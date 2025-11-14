using API_12.Models;
using Microsoft.EntityFrameworkCore;

namespace API_12.Data

{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;DataBase=API_12;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
