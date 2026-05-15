using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore; // Ensure this is added for MigrateAsync and AnyAsync
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Data.SqlClient; // Added for SqlException handling

namespace Ordering.Infrastructure.Data.Extensions;

public static class DatabaseExtensions
{
    public static async Task InitialiseDatabseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // --- RETRY LOGIC START ---
        int retryCount = 0;
        while (retryCount < 6)
        {
            try
            {
                // We await it properly now instead of using GetAwaiter().GetResult()
                await context.Database.MigrateAsync();

                // If migration succeeds, move to seeding
                await SeedAsync(context);
                Console.WriteLine("Database migration and seeding completed successfully.");
                break;
            }
            catch (SqlException ex)
            {
                retryCount++;
                Console.WriteLine($"SQL Server is starting up (Attempt {retryCount}/6). Retrying in 5 seconds...");

                if (retryCount >= 6) throw; // Give up after 30 seconds total

                await Task.Delay(5000); // Wait 5 seconds
            }
            catch (Exception ex)
            {
                // Handle other potential startup errors
                retryCount++;
                Console.WriteLine($"Database not ready: {ex.Message}. Retrying...");
                if (retryCount >= 6) throw;
                await Task.Delay(5000);
            }
        }
        // --- RETRY LOGIC END ---
    }

    private static async Task SeedAsync(ApplicationDbContext context)
    {
        await SeedCustomerAsync(context);
        await SeedProductAsync(context);
        await SeedOrderWithItemsAsync(context);
    }

    private static async Task SeedCustomerAsync(ApplicationDbContext context)
    {
        if (!await context.Customers.AnyAsync())
        {
            await context.Customers.AddRangeAsync(InitialData.Customers);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedProductAsync(ApplicationDbContext context)
    {
        if (!await context.Products.AnyAsync())
        {
            await context.Products.AddRangeAsync(InitialData.Products);
            await context.SaveChangesAsync();
        }
    }

    private static async Task SeedOrderWithItemsAsync(ApplicationDbContext context)
    {
        if (!await context.Orders.AnyAsync())
        {
            await context.Orders.AddRangeAsync(InitialData.OrdersWithItems);
            await context.SaveChangesAsync();
        }
    }
}