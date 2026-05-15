namespace BuildingBlocks.Messaging.Events;

public record CatalogProductCreatedIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
}  