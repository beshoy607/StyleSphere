using Microsoft.EntityFrameworkCore;
using StyleSphere.Models;

namespace StyleSphere.Data;

// Maps the classes to the tables that database/01_schema.sql creates. The script
// owns the schema, so rules such as CHECK constraints live there and not here.
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Shipper> Shippers => Set<Shipper>();
    public DbSet<Shipment> Shipments => Set<Shipment>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void ConfigureConventions(ModelConfigurationBuilder conventions) =>
        conventions.Properties<decimal>().HavePrecision(10, 2);

    protected override void OnModelCreating(ModelBuilder model)
    {
        // The tables have singular names; EF Core would look for plural ones.
        model.Entity<User>().ToTable("User");
        model.Entity<Category>().ToTable("Category");
        model.Entity<Product>().ToTable("Product").Property(p => p.ImageName).HasColumnName("Image");
        model.Entity<Cart>().ToTable("Cart");
        model.Entity<CartItem>().ToTable("CartItem");
        model.Entity<Order>().ToTable("Order").Property(o => o.OrderDate).HasColumnType("date");
        model.Entity<OrderItem>().ToTable("OrderItem");
        model.Entity<Payment>().ToTable("Payment").Property(p => p.PaymentDate).HasColumnType("date");
        model.Entity<Shipper>().ToTable("Shipper");
        model.Entity<Shipment>().ToTable("Shipment");
        model.Entity<Review>().ToTable("Review").Property(r => r.ReviewDate).HasColumnType("date");
    }
}
