using FoodDeliveryAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace FoodDeliveryAPI.Data
{
    public class FoodDeliveryDbContext : DbContext
    {
        public FoodDeliveryDbContext(DbContextOptions<FoodDeliveryDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<RestaurantOwner> RestaurantOwners { get; set; }

        public DbSet<DeliveryPartner> DeliveryPartners { get; set; }
        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Cuisine> Cuisines { get; set; }
        public DbSet<MenuItem> MenuItems { get; set; }

        public DbSet<Cart> Carts { get; set; }

        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<Order> Orders { get; set; }

        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DeliveryAssignment> DeliveryAssignments { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
        public DbSet<Checkout> Checkouts { get; set; }
        public DbSet<PlatformSettings> PlatformSettings { get; set; }
        public DbSet<SupportIssue> SupportIssues { get; set; }
        public DbSet<MenuItemRating> MenuItemRatings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SupportIssue>()
                .Property(s => s.IssueType)
                .HasConversion<string>();

            modelBuilder.Entity<SupportIssue>()
                .Property(s => s.Status)
                .HasConversion<string>();

            modelBuilder.Entity<SupportIssue>()
                .Property(s => s.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<SupportIssue>()
                .Property(s => s.ResolutionType)
                .HasConversion<string>();
   
    }
    public DbSet<AuditLog> AuditLogs { get; set; }
}
}