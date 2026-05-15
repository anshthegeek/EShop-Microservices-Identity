using BuildingBlocks.Messaging.Events;
using MassTransit; 

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class CatalogProductUpdatedIntegrationHandler(
    IApplicationDbContext dbContext,
    ILogger<CatalogProductUpdatedIntegrationHandler> logger)
    : IConsumer<CatalogProductUpdatedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CatalogProductUpdatedIntegrationEvent> context)
    {
        logger.LogInformation("Integration Event consumed: {IntegrationEvent}", context.Message.GetType().Name);

        var productId = ProductId.Of(context.Message.Id);
        var product = await dbContext.Products.FindAsync(new object[] { productId }, context.CancellationToken);

        if (product != null)
        {
            // Now this method exists in your Domain!
            product.Update(context.Message.Name, context.Message.Price);

            await dbContext.SaveChangesAsync(context.CancellationToken);
            logger.LogInformation("Product {ProductId} successfully updated in Ordering database", context.Message.Id);
        }
        else
        {
            logger.LogWarning("Product {ProductId} not found in Ordering database for update.", context.Message.Id);
        }
    }
}