
using BuildingBlocks.Messaging.Events;
using MassTransit;

namespace CatalogApi.Products.CreateProduct;

public record CreateProductCommand(string Name, List<string> Category, string Description, string ImageFile, decimal Price)
     : ICommand<CreateProductResult>;

public record CreateProductResult(Guid Id);

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("Name is required");
        RuleFor(x => x.Category).NotEmpty().WithMessage("Category is required");
        RuleFor(x => x.ImageFile).NotEmpty().WithMessage("ImageFile is required");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Price must be greater than 0");
    }
}

internal class CreateProductCommandHandler(
    IDocumentSession session,
    IPublishEndpoint publishEndpoint) // Injecting MassTransit Publish Endpoint
    : ICommandHandler<CreateProductCommand, CreateProductResult>
{
    public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        // 1. Create Product entity from command object.  
        var product = new Product
        {
            Name = command.Name,
            Category = command.Category,
            Description = command.Description,
            ImageFile = command.ImageFile,
            Price = command.Price
        };

        // 2. Save to Catalog database (Marten/Postgres)
        session.Store(product);
        await session.SaveChangesAsync(cancellationToken);

        // 3. Publish ProductCreatedIntegrationEvent to RabbitMQ
        // This ensures the Ordering service gets a copy of this product
        await publishEndpoint.Publish(new CatalogProductCreatedIntegrationEvent
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        }, cancellationToken);

        // 4. Return result
        return new CreateProductResult(product.Id);
    }
}