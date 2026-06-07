using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

public class TotalChainEcommerceApiNetContext : Microsoft.EntityFrameworkCore.DbContext
{
    public TotalChainEcommerceApiNetContext(DbContextOptions<TotalChainEcommerceApiNetContext> options) : base(options) { }

    public DbSet<Category> Categories { get; set; }
    public DbSet<SubCategory> SubCategories { get; set; }
    public DbSet<Reference> References { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Stock> Stocks { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Cart> Carts { get; set; }
    public DbSet<CartDetail> CartDetails { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }
    public DbSet<EmailQueue> EmailQueues { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Kardex> Kardexes { get; set; }
    public DbSet<NotificationQueue> NotificationQueues { get; set; }
    public DbSet<Shipment> Shipments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Seed();
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<SubCategory>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.CategoryId).IsRequired();
            entity.HasOne(d => d.Category).WithMany(p => p.SubCategories).HasForeignKey(d => d.CategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Reference>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.SubCategoryId).IsRequired();
            entity.HasOne(d => d.SubCategory).WithMany(p => p.References).HasForeignKey(d => d.SubCategoryId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Code).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.ImageProduct).HasMaxLength(500);
            entity.Property(e => e.ReferenceId).IsRequired();
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.CostPrice).HasColumnType("decimal(18,2)");
            entity.HasOne(d => d.Reference).WithMany(p => p.Products).HasForeignKey(d => d.ReferenceId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Stock>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductId).IsRequired();
            entity.Property(e => e.Warehouse).HasMaxLength(200);
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
            entity.HasOne(d => d.Product).WithMany(p => p.Stocks).HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Email).HasName("PK__Users__A9D10535B2F51717");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Password).HasMaxLength(500);
            entity.Property(e => e.Role).HasMaxLength(50);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
        });

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(c => c.IdCart);
            entity.Property(c => c.TotalPrice).HasPrecision(18, 2);
            entity.HasOne(c => c.User).WithOne(u => u.Cart).HasForeignKey<Cart>(c => c.UserEmail).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CartDetail>(entity =>
        {
            entity.HasKey(cd => cd.IdCartDetail);
            entity.Property(c => c.Price).HasPrecision(18, 2);
            entity.HasOne(cd => cd.Cart).WithMany(c => c.CartDetails).HasForeignKey(cd => cd.CartId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(cd => cd.Product).WithMany().HasForeignKey(cd => cd.ProductId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(o => o.IdOrder);
            entity.Property(o => o.Total).HasPrecision(18, 2);
            entity.HasOne(o => o.Cart).WithMany().HasForeignKey(o => o.CartId).OnDelete(DeleteBehavior.NoAction);
            entity.HasOne(o => o.User).WithMany(u => u.Orders).HasForeignKey(o => o.UserEmail).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<OrderDetail>(entity =>
        {
            entity.HasKey(od => od.IdOrderDetail);
            entity.Property(od => od.Price).HasPrecision(18, 2);
            entity.HasOne(od => od.Order).WithMany(o => o.OrderDetails).HasForeignKey(od => od.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(od => od.Product).WithMany().HasForeignKey(od => od.ProductId).OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Kardex>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductId).IsRequired();
            entity.Property(e => e.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.MovementType).HasConversion<string>().HasMaxLength(50);
            entity.HasOne(d => d.Product).WithMany(p => p.Kardexes).HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.EntityName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.EntityId).HasMaxLength(100);
            entity.Property(e => e.Action).HasColumnName("AuditAction").HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.ChangedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<NotificationQueue>(entity =>
        {
            entity.HasKey(e => e.NotificationQueueId);
            entity.Property(e => e.NotificationQueueId).ValueGeneratedOnAdd();
            entity.Property(e => e.PhoneNumber).HasMaxLength(20).IsRequired();
            entity.Property(e => e.Message).HasMaxLength(500).IsRequired();
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.ErrorMessage).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.HasOne(d => d.Order).WithMany().HasForeignKey(d => d.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).ValueGeneratedOnAdd();
            entity.Property(e => e.TrackingNumber).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.TrackingNumber).IsUnique();
            entity.Property(e => e.Status).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.OriginAddress).HasMaxLength(500);
            entity.Property(e => e.DestinationAddress).HasMaxLength(500).IsRequired();
            entity.Property(e => e.UserEmail).HasMaxLength(100).IsRequired();
            entity.HasOne(e => e.Order).WithMany().HasForeignKey(e => e.OrderId).OnDelete(DeleteBehavior.Cascade);
        });

    }
}
