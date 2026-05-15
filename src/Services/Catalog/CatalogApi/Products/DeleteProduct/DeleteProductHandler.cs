using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace CatalogApi.Products.DeleteProduct;

public record DeleteProductCommand(Guid Id) : ICommand<DeleteProductResult>;
public record DeleteProductResult(bool IsSuccess);

public class DeleteProductCommandValidator : AbstractValidator<DeleteProductCommand>
{
    public DeleteProductCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Product ID is required");
    }
}

internal class DeleteProductCommandHandler(
    IDocumentSession session,
    IPublishEndpoint publishEndpoint) // Injected MassTransit publish endpoint
    : ICommandHandler<DeleteProductCommand, DeleteProductResult>
{
    public async Task<DeleteProductResult> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        // 1. Delete from the Catalog database (Marten)
        session.Delete<Product>(command.Id);
        await session.SaveChangesAsync(cancellationToken);

        // 2. Publish the integration event to RabbitMQ
        // This ensures Ordering.API knows to delete its local copy of the product
        await publishEndpoint.Publish(new CatalogProductDeletedIntegrationEvent
        {
            Id = command.Id
        }, cancellationToken);

        return new DeleteProductResult(true);
    }
}