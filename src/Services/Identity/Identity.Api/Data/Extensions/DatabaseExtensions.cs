using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Identity.API.Data; // Ensure this matches your actual namespace for ApplicationDbContext

namespace Identity.Api.Data.Extensions;

public static class DatabaseExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        int retryCount = 0;
        // Retry loop to handle SQL Server startup delay after 'down -v'
        while (retryCount < 6)
        {
            try
            {
                // This command creates the database and applies all migrations
                await context.Database.MigrateAsync();
                Console.WriteLine("Identity database initialized successfully.");
                break;
            }
            catch (SqlException)
            {
                retryCount++;
                Console.WriteLine($"SQL Server not ready... Attempt {retryCount}/6. Retrying in 5s.");
                await Task.Delay(5000);

                if (retryCount >= 6) throw;
            }
        }
    }
}