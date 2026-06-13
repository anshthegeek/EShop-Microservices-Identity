using BuildingBlocks.Messaging.Events;
using MassTransit;
namespace Ordering.Application.Orders.EventHandlers.Integration;

public class ContactFormSubmittedConsumer : IConsumer<ContactFormSubmittedEvent>
{
    private readonly IApplicationDbContext _dbContext;

    public ContactFormSubmittedConsumer(IApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task Consume(ConsumeContext<ContactFormSubmittedEvent> context)
    {
        var messageData = context.Message;

        // Maps event fields cleanly to your fixed entity constructor
        var submission = new ContactSubmission(
            messageData.Name,
            messageData.EmailAddress,
            messageData.Message
        );

        // 🌟 FIX: Use AddAsync safely
        await _dbContext.ContactSubmissions.AddAsync(submission, context.CancellationToken);
        await _dbContext.SaveChangesAsync(context.CancellationToken);
    }
}

