

namespace Basket.API.Basket.GetBasket;


public record GetBasketQuery(string UserName) : IQuery<GetBasketResult>;
public record GetBasketResult(ShoppingCart Cart);


public class GetBasketQueryHandler(IBasketRepository repository) 
    : IQueryHandler<GetBasketQuery, GetBasketResult>
{
   public async Task<GetBasketResult> Handle(GetBasketQuery query, CancellationToken cancellationToken)
{
    // get basket from database
    var basket = await repository.GetBasket(query.UserName);

    // If basket is null, return a new ShoppingCart object so the UI doesn't crash or 404
    return new GetBasketResult(basket ?? new ShoppingCart(query.UserName));
}
}
