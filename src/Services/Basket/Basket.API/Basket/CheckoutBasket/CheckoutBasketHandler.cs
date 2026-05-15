using BuildingBlocks.Messaging.Events;
using MassTransit; 
using System.Security.Claims;

namespace Basket.API.Basket.CheckoutBasket;

// 1. Command and Result Records
public record CheckoutBasketCommand(BasketCheckoutDto BasketCheckoutDto)
    : ICommand<CheckoutBasketResult>;

public record CheckoutBasketResult(bool IsSuccess);

// 2. Command Validator
public class CheckoutBasketCommandValidator : AbstractValidator<CheckoutBasketCommand>
{
    public CheckoutBasketCommandValidator()
    {
        RuleFor(x => x.BasketCheckoutDto).NotNull().WithMessage("BasketCheckoutDto can't be null");
    }
}

// 3. The Handler implementation
internal class CheckoutBasketCommandHandler(
    IBasketRepository repository,
    IPublishEndpoint publishEndpoint,
    IHttpContextAccessor httpContextAccessor)
    : ICommandHandler<CheckoutBasketCommand, CheckoutBasketResult>
{
    public async Task<CheckoutBasketResult> Handle(CheckoutBasketCommand command, CancellationToken cancellationToken)
    {
        // --- IMPROVED IDENTITY RETRIEVAL ---
        var user = httpContextAccessor.HttpContext?.User;

        // Try standard NameIdentifier, then 'sub' (Subject), then 'id'
        var actualUserId = user?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? user?.FindFirst("sub")?.Value
                           ?? user?.FindFirst("id")?.Value;

        // Try standard Name, then 'name', then 'preferred_username'
        var actualUserName = user?.Identity?.Name
                             ?? user?.FindFirst(ClaimTypes.Name)?.Value
                             ?? user?.FindFirst("name")?.Value;

        // Safety Check: If we still can't find the user, we can't process the order
        if (string.IsNullOrEmpty(actualUserId) || string.IsNullOrEmpty(actualUserName))
        {
            return new CheckoutBasketResult(false);
        }

        var normalizedUserName = actualUserName.ToLowerInvariant();

        // 1. Get existing basket using the identity from the TOKEN
        var basket = await repository.GetBasket(normalizedUserName, cancellationToken);
        if (basket == null)
        {
            return new CheckoutBasketResult(false);
        }

        // 2. Map the DTO to the Integration Event
        var eventMessage = command.BasketCheckoutDto.Adapt<BasketCheckoutEvent>();

        // 3. AUTOMATIC OVERRIDE: Force the correct Identity from the Token
        // This ensures the user gets their own unique record in the Ordering DB
        eventMessage.CustomerId = Guid.Parse(actualUserId);
        eventMessage.UserName = normalizedUserName;
        eventMessage.TotalPrice = basket.TotalPrice;

        // 4. DATA INTEGRITY: Map items from the server-side basket
        eventMessage.Items = basket.Items.Select(item => new BasketCheckoutItemModel
        { 
            ProductId = item.ProductId,
            Quantity = item.Quantity,
            Price = item.Price
        }).ToList();

        // 5. Send to RabbitMQ
        await publishEndpoint.Publish(eventMessage, cancellationToken);

        // 6. Cleanup: Delete the basket
        await repository.DeleteBasket(normalizedUserName, cancellationToken);

        return new CheckoutBasketResult(true);
    }
}