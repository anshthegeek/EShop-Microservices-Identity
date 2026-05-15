namespace BuildingBlocks.Messaging.Events;

public record CatalogProductDeletedIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
}