using InventoryControl.Domain.Model;
using Microsoft.EntityFrameworkCore;

namespace InventoryControl.Infrastructure.Data;

/// <summary>Контекст базы данных (SQLite) для Entity Framework Core.</summary>
public class Context : DbContext
{
    public Context(DbContextOptions<Context> options) : base(options) { }

    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Sale> Sales { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Supplier>(e =>
        {
            e.Property(s => s.Name).IsRequired().HasMaxLength(200);
            e.Property(s => s.Phone).HasMaxLength(50);
            e.Property(s => s.Email).HasMaxLength(200);
        });

        modelBuilder.Entity<Product>(e =>
        {
            e.Property(p => p.Article).IsRequired().HasMaxLength(50);
            e.HasIndex(p => p.Article).IsUnique();
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            // Поставщик удалён — товар остаётся без поставщика
            e.HasOne(p => p.Supplier).WithMany(s => s.Products)
             .HasForeignKey(p => p.SupplierId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Sale>(e =>
        {
            e.HasOne(s => s.Product).WithMany(p => p.Sales)
             .HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PurchaseOrder>(e =>
        {
            e.Ignore(o => o.ExpectedDate);
            e.HasOne(o => o.Product).WithMany(p => p.PurchaseOrders)
             .HasForeignKey(o => o.ProductId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(o => o.Supplier).WithMany(s => s.PurchaseOrders)
             .HasForeignKey(o => o.SupplierId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
