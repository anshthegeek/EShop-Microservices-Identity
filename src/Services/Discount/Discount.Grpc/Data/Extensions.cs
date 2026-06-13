using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Discount.Grpc.Data;

public static class Extensions
{
    // FIXED: Changed return type to 'async Task<IApplicationBuilder>'
    public static async Task<IApplicationBuilder> UseMigration(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        using var dbcontext = scope.ServiceProvider.GetRequiredService<DiscountContext>();

        // FIXED: Added 'await' to guarantee the database is fully ready on startup
        await dbcontext.Database.MigrateAsync();

        return app;
    }
}