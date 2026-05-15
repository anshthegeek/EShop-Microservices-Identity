using Discount.Grpc.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Grpc.Data;

public class DiscountContext : DbContext
{ 
    public DbSet<Coupon> Coupons { get; set; }

    public DiscountContext(DbContextOptions<DiscountContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coupon>().HasData(
            new Coupon { ID = 1, ProductName = "IPhone XI", Description = "IPhone Discount", Amount = 150 },
            new Coupon { ID = 2, ProductName = "Samsung 10", Description = "Samsung Discount", Amount = 90 }
            ); 
            
    }
}
