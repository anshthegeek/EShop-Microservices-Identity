using Basket.API.Models;
using BuildingBlocks.CQRS;
using Discount.Grpc;
using System.Threading;
using System.Threading.Tasks;

namespace Basket.API.Basket.GetBasket;

public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;
public record GetBasketResult(ShoppingCart Cart);

public class GetBasketQueryHandler
    (IBasketRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProto)
    : IQueryHandler<GetBasketQuery, GetBasketResult>
{
    public async Task<GetBasketResult> Handle(GetBasketQuery query, CancellationToken cancellationToken)
    {
        // 1. Fetch the raw baseline basket from the Redis distributed cache
        var basket = await repository.GetBasket(query.UserName, cancellationToken);

        if (basket == null)
        {
            return new GetBasketResult(new ShoppingCart(query.UserName));
        }

        decimal runningTotal = 0;

        foreach (var item in basket.Items)
        {
            // 2. Fetch the corresponding coupon value dynamically via gRPC
            var coupon = await discountProto.GetDiscountAsync(
                new GetDiscountRequest { ProductName = item.ProductName },
                cancellationToken: cancellationToken);

            decimal discountAmount = (decimal)coupon.Amount;

            // 🌟 THE FIX: Calculate the running grand total using a temporary discounted price.
            // This prevents your original item.Price from getting broken inside Redis later!
            var itemDiscountedPrice = item.Price - discountAmount;

            runningTotal += (itemDiscountedPrice * item.Quantity);
            item.Price = itemDiscountedPrice;
        }

        // 3. Assign the mathematically sound aggregated total
        basket.TotalPrice = runningTotal;

        return new GetBasketResult(basket);
    }
}