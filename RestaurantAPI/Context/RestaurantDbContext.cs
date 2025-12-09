using Microsoft.EntityFrameworkCore;
using RestaurantAPI.Models;

namespace RestaurantAPI.Context
{
    public class RestaurantDbContext : DbContext
    {
        public RestaurantDbContext(DbContextOptions options) : base(options)
        {
        }

        protected RestaurantDbContext()
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<OrderMaster> OrderMasters { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.Entity<FoodItem>().Property(x => x.Price).HasColumnType("decimal(18, 2)");
        //    modelBuilder.Entity<OrderDetail>().Property(x => x.FoodItemPrice).HasColumnType("decimal(18,2)");
        //    modelBuilder.Entity<OrderMaster>().Property(x => x.GrandTotal).HasColumnType("decimal(18, 2)");
        //}
    }
}

// MultipleActiveResultSets=True
//means to allows for the execution of multiple batches
//or the maintenance of multiple active default result sets on a single connection