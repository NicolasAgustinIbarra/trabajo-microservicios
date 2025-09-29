using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;

namespace OrderService.Persistence.Context;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.Id);

            
            entity.Property(o => o.ShippingAddress)
                  .HasMaxLength(500)  
                  .IsRequired();

            entity.HasMany(o => o.OrderItems)
                  .WithOne()
                  .HasForeignKey("OrderId")
                  .OnDelete(DeleteBehavior.Cascade);

            entity.Property(o => o.CustomerName)
                  .HasMaxLength(100)
                  .IsRequired();

            entity.Property(o => o.Total)
                  .HasPrecision(18, 2);

            entity.Property(o => o.Status)
                  .HasConversion<string>();
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(oi => oi.Id);

            entity.Property(oi => oi.ProductName)
                  .HasMaxLength(200)
                  .IsRequired();

            entity.Property(oi => oi.UnitPrice)
                  .HasPrecision(18, 2);

            entity.Property(oi => oi.Description)
                  .HasMaxLength(500);
        });
    }
}
