using BuildingBlocks.Messaging.Events;
using MassTransit;
using Microsoft.Extensions.Logging;
using Ordering.Application.Data;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class CatalogProductCreatedIntegrationHandler
    : IConsumer<CatalogProductCreatedIntegrationEvent>
{
    private readonly IApplicationDbContext _dbContext;
    private readonly ILogger<CatalogProductCreatedIntegrationHandler> _logger;

    public CatalogProductCreatedIntegrationHandler(IApplicationDbContext dbContext, ILogger<CatalogProductCreatedIntegrationHandler> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CatalogProductCreatedIntegrationEvent> context)
    {
        _logger.LogInformation("Integration Event consumed: {IntegrationEvent}", context.Message.GetType().Name);

        var message = context.Message;

        // 1. Create a new Product entity for the Ordering database
        // This ensures the local Products table stays in sync with the Catalog
        var product = Product.Create(
            ProductId.Of(message.Id),
            message.Name,
            message.Price);

        // 2. Add to the local Products table in OrderDb
        _dbContext.Products.Add(product);

        // 3. Save changes
        await _dbContext.SaveChangesAsync(context.CancellationToken);

        _logger.LogInformation("Product with ID {ProductId} successfully synced to Ordering DB", message.Id);
    }
}