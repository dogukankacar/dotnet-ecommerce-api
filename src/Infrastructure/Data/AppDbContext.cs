namespace ECommerceAPI.Infrastructure.Data;

using ECommerceAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // RowVersion → otomatik SQL Server timestamp
        mb.Entity<Product>().Property(p => p.RowVersion).IsRowVersion();
        mb.Entity<Order>().Property(o => o.RowVersion).IsRowVersion();

        // Decimal precision
        mb.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        mb.Entity<Order>().Property(o => o.TotalAmount).HasPrecision(18, 2);
        mb.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);

        // Index'ler → sorgu performansı
        mb.Entity<User>().HasIndex(u => u.Email).IsUnique();
        mb.Entity<Product>().HasIndex(p => p.CategoryId);
        mb.Entity<Product>().HasIndex(p => p.IsActive);
        mb.Entity<Order>().HasIndex(o => o.UserId);
    }
}