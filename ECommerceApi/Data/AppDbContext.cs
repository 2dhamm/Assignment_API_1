using Microsoft.EntityFrameworkCore;
    using ECommerceApi.Models;

    namespace ECommerceApi.Data;

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Category> Categories => Set<Category>();
public DbSet<Product> Products => Set<Product>();
public DbSet<Customer> Customers => Set<Customer>();
public DbSet<Order> Orders => Set<Order>();
public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().ToTable("Categories");
modelBuilder.Entity<Category>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Product>().ToTable("Products");
modelBuilder.Entity<Product>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Product>().Property(x => x.Price).HasPrecision(18, 2);
modelBuilder.Entity<Customer>().ToTable("Customers");
modelBuilder.Entity<Customer>().Property(x => x.Name).HasMaxLength(150).IsRequired();
modelBuilder.Entity<Customer>().Property(x => x.Email).HasMaxLength(320).IsRequired();
modelBuilder.Entity<Order>().ToTable("Orders");
modelBuilder.Entity<OrderDetail>().ToTable("OrderDetails");
modelBuilder.Entity<Product>().HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
modelBuilder.Entity<Order>().HasOne(x => x.Customer).WithMany(x => x.Orders).HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
modelBuilder.Entity<OrderDetail>().HasKey(x => new { x.OrderId, x.ProductId });
modelBuilder.Entity<OrderDetail>().HasOne(x => x.Order).WithMany(x => x.OrderDetails).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
modelBuilder.Entity<OrderDetail>().HasOne(x => x.Product).WithMany(x => x.OrderDetails).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        }
    }
