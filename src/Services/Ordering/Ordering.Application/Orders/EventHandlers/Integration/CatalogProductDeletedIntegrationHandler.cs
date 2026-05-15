using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using Ordering.Application.Data;
using Ordering.Domain.ValueObjects; // 1. Added this to access ProductId

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class CatalogProductDeletedIntegrationHandler(
    IApplicationDbContext dbContext,
    ILogger<CatalogProductDeletedIntegrationHandler> logger)
    : IConsumer<CatalogProductDeletedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CatalogProductDeletedIntegrationEvent> context)
    {
        logger.LogInformation("Integration Event consumed: {IntegrationEvent}", context.Message.GetType().Name);

        // 2. FIX: Convert the raw Guid from the message into the Domain-specific ProductId
        var productId = ProductId.Of(context.Message.Id);

        // 3. Find the product using the correct type
        var product = await dbContext.Products.FindAsync(new object[] { productId }, context.CancellationToken);

        if (product != null)
        {
            logger.LogInformation("Deleting product {ProductId} from Ordering database", context.Message.Id);

            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync(context.CancellationToken);

            logger.LogInformation("Product {ProductId} successfully deleted from Ordering database", context.Message.Id);
        }
        else
        {
            logger.LogWarning("Product {ProductId} not found in Ordering database. Skipping delete.", context.Message.Id);
        }
    }
}