using BuildingBlocks.Messaging.Events;

namespace BuildingBlocks.Messaging.Events;

// C# records are perfect for messages because they are immutable by default
public record ContactFormSubmittedEvent : IntegrationEvent
{
    public string Name { get; init; } = default!;
    public string EmailAddress { get; init; } = default!;
    public string Message { get; init; } = default!;
}