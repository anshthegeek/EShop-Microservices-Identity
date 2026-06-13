using Discount.Grpc.Data;
using Discount.Grpc.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddGrpc();
builder.Services.AddDbContext<DiscountContext>(opts =>
    opts.UseSqlite(builder.Configuration.GetConnectionString("Database")));

var app = builder.Build();

// Configure the HTTP request pipeline. 
try
{
    // 1. Run standard migrations structure definitions safely
    await app.UseMigration();

    using (var scope = app.Services.CreateScope())
    {
        var services = scope.ServiceProvider;
        var context = services.GetRequiredService<DiscountContext>();

        // 2. 🌟 DYNAMIC METADATA INITIALIZER:
        // If the table is empty, we dynamically read whatever you configured 
        // inside your DiscountContext.cs HasData block without any hardcoding!
        if (!context.Coupons.Any())
        {
            var entityType = context.Model.FindEntityType(typeof(Discount.Grpc.Models.Coupon));
            var contextSeedData = entityType?.GetSeedData();

            if (contextSeedData != null && contextSeedData.Any())
            {
                context.Coupons.AddRange(contextSeedData.Cast<Discount.Grpc.Models.Coupon>());
                await context.SaveChangesAsync();
            }
        }
    }
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred during dynamic database initialization.");
}

app.MapGrpcService<DiscountService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();