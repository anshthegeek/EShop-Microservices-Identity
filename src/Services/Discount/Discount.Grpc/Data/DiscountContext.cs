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
            new Coupon { ID = 1, ProductName = "IPhone X", Description = "IPhone Discount", Amount = 300 },
            new Coupon { ID = 2, ProductName = "Samsung", Description = "Samsung Discount", Amount = 90 },
            new Coupon { ID = 3, ProductName = "Xiaomi Mi", Description = "Xiaomi Discount", Amount = 100 }, 
            new Coupon { ID = 4, ProductName = "Redmi", Description = "Redmi Discount", Amount = 50 },
            new Coupon { ID = 5, ProductName = "OnePlus", Description = "OnePlus Discount", Amount = 120 },
            new Coupon { ID = 6, ProductName = "Huawei Plus", Description = "Huawei Discount", Amount = 80 },
            new Coupon { ID = 7, ProductName = "Namit", Description = "Namit Discount", Amount = 46 }
        );
    }
}
