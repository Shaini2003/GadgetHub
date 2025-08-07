using GadgetHub.Models;
using Microsoft.EntityFrameworkCore;

namespace GadgetHub.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Distributor> Distributors { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<QuotationRequest> QuotationRequests { get; set; }
        public DbSet<QuotationResponse> QuotationResponses { get; set; }
        public DbSet<DistributorOrder> DistributorOrders { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure decimal precision for Product.BasePrice
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
            // Configure decimal precision for Quotation.PricePerUnit
            modelBuilder.Entity<Quotation>()
                .Property(q => q.PricePerUnit)
                .HasPrecision(18, 2);


            // OrderItem -> Product (many to one)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Product)
                .WithMany()
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            // OrderItem -> Order (many to one)
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.OrderItems)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Order -> Customer (many to one)
            modelBuilder.Entity<Order>()
                .HasOne(o => o.Customer)
                .WithMany(c => c.Orders)
                .HasForeignKey(o => o.CustomerId)
                .OnDelete(DeleteBehavior.NoAction);

            // Quotation -> Distributor (many to one)
            modelBuilder.Entity<Quotation>()
                .HasOne(q => q.Distributor)
                .WithMany()
                .HasForeignKey(q => q.DistributorId)
                .OnDelete(DeleteBehavior.NoAction);

            // Quotation -> OrderItem (many to one)
            modelBuilder.Entity<Quotation>()
                .HasOne(q => q.OrderItem)
                .WithMany()
                .HasForeignKey(q => q.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification -> Customer (many to one)
            modelBuilder.Entity<Notification>()
                .HasOne(n => n.Customer)
                .WithMany(c => c.Notifications)
                .HasForeignKey(n => n.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
