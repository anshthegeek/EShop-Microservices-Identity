using Discount.Grpc;

namespace Basket.API.Basket.StoreBasket;

public record StoreBasketCommand(ShoppingCart Cart) : ICommand<StoreBasketResult>;
public record StoreBasketResult(string UserName, ShoppingCart Cart);

public class StoreBasketCommandValidator : AbstractValidator<StoreBasketCommand>
{
    public StoreBasketCommandValidator()
    {
        RuleFor(x => x.Cart).NotNull().WithMessage("Cart can not be null");
        RuleFor(x => x.Cart.UserName).NotEmpty().WithMessage("UserName is required");
    }
}

public class StoreBasketCommandHandler
    (IBasketRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProto)
    : ICommandHandler<StoreBasketCommand, StoreBasketResult>
{
    public async Task<StoreBasketResult> Handle(StoreBasketCommand command, CancellationToken cancellationToken)
    {
        // 1. Calculate the stable total price on the backend before caching
        await CalculateBasketTotal(command.Cart, cancellationToken);

        // 2. Persist the state directly to the database cache
        await repository.StoreBasket(command.Cart, cancellationToken);

        return new StoreBasketResult(command.Cart.UserName, command.Cart);
    }

    private async Task CalculateBasketTotal(ShoppingCart cart, CancellationToken cancellationToken)
    {
        decimal runningTotal = 0;

        foreach (var item in cart.Items)
        {
            var coupon = await discountProto.GetDiscountAsync(
                new GetDiscountRequest { ProductName = item.ProductName },
                cancellationToken: cancellationToken);

            // 💡 PRODUCTION FIX: Calculate the true discounted total for this item 
            // without modifying the base item.Price field inside the database cache record.
            decimal discountAmount = (decimal)coupon.Amount;
            runningTotal += ((item.Price - discountAmount) * item.Quantity);
        }

        // Assign the aggregated sum to the total property
        cart.TotalPrice = runningTotal;
    }
}