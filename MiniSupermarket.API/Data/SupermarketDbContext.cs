using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasCharSet("utf8mb4").UseCollation("utf8mb4_unicode_ci");

        var users = modelBuilder.Entity<User>();
        users.HasAlternateKey(user => user.Username);
        users.Property(user => user.IsActive).HasDefaultValue(true).HasSentinel(true);

        modelBuilder.Entity<Category>().HasIndex(category => category.CategoryName).IsUnique();

        var products = modelBuilder.Entity<Product>();
        products.HasIndex(product => product.Barcode).IsUnique();
        products.HasOne<Category>().WithMany().HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        products.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Products_Price", "Price >= 0");
            table.HasCheckConstraint("CK_Products_StockQuantity", "StockQuantity >= 0");
        });

        var customers = modelBuilder.Entity<Customer>();
        customers.HasIndex(customer => customer.PhoneNumber).IsUnique();
        customers.Property(customer => customer.RewardPoints).HasDefaultValue(0);
        customers.Property(customer => customer.MembershipRank).HasDefaultValue("Chuẩn");

        var orders = modelBuilder.Entity<Order>();
        orders.HasIndex(order => order.OrderCode).IsUnique();
        orders.Property(order => order.CreatedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        orders.Property(order => order.RewardPoints).HasDefaultValue(0);
        orders.HasOne<User>().WithMany().HasForeignKey(order => order.CashierUsername)
            .HasPrincipalKey(user => user.Username).OnDelete(DeleteBehavior.Restrict);
        orders.HasOne<Customer>().WithMany().HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        var details = modelBuilder.Entity<OrderDetail>();
        details.HasOne<Order>().WithMany().HasForeignKey(detail => detail.OrderId);
        details.HasOne<Product>().WithMany().HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        details.ToTable(table => table.HasCheckConstraint("CK_OrderDetails_Quantity", "Quantity > 0"));

        SupermarketSeedData.Configure(modelBuilder);
    }
}
