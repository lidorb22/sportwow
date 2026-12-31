using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }   // טבלת המוצרים
        public DbSet<AppUser> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // SQLite לא יודע למיין decimal, לכן הוא יישמר כ-double
            modelBuilder.Entity<Product>().Property(p => p.Price).HasConversion<double>();

            modelBuilder.Entity<AppUser>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Category>().HasData(
    new Category { Id = 1, Name = "Football" },
    new Category { Id = 2, Name = "Basketball" },
    new Category { Id = 3, Name = "Tennis" },
    new Category { Id = 4, Name = "Fitness" }
);

            // נתונים התחלתיים
            modelBuilder.Entity<Product>().HasData(SeedData.GetProducts());

            modelBuilder.Entity<CartItem>().HasIndex(c => new { c.UserId, c.ProductId }).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.CheckoutId).IsUnique();
            modelBuilder.Entity<Order>().Property(o => o.Total).HasConversion<double>();
            modelBuilder.Entity<OrderItem>().Property(i => i.UnitPrice).HasConversion<double>();
        }
    }
}