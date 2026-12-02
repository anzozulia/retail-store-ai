using Microsoft.EntityFrameworkCore;

namespace RetailStore.Models;

public class RetailStoreContext : DbContext
{
    public RetailStoreContext(DbContextOptions<RetailStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Forecast> Forecasts { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Categories_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Customers_Email").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Forecast>(entity =>
        {
            entity.HasKey(e => e.ProductId);

            entity.Property(e => e.ProductId).ValueGeneratedNever();
            entity.Property(e => e.AvgWeeklySales).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CalculatedAt)
                .HasDefaultValueSql("(getdate())", "DF_Forecasts_CalculatedAt")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Product).WithOne(p => p.Forecast)
                .HasForeignKey<Forecast>(d => d.ProductId)
                .HasConstraintName("FK_Forecasts_Products");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(e => e.Name, "UQ_Products_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Products_Categories");
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.ToTable(tb => tb.HasTrigger("trg_Sales_Insert"));

            entity.Property(e => e.Price).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.SaleDate)
                .HasDefaultValueSql("(getdate())", "DF_Sales_SaleDate")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Customer).WithMany(p => p.Sales)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Sales_Customers");

            entity.HasOne(d => d.Product).WithMany(p => p.Sales)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Sales_Products");
        });
    }
}
