namespace Basket.API.Basket;

public class BasketRepository(IDocumentSession session) : IBasketRepository
{
    public async Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
    {
        // 1. Normalize the userName to ensure consistency with the Token/Cache
        var normalizedName = userName.ToLowerInvariant();

        // 2. Load the basket from Marten (Postgres)
        // LoadAsync returns null if not found. We return null gracefully
        // so the CachedBasketRepository can handle the fallback correctly.
        var basket = await session.LoadAsync<ShoppingCart>(normalizedName, cancellationToken);

        return basket!;
    }

    public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
    {
        // 3. Ensure the UserName is normalized before it becomes a Primary Key
        basket.UserName = basket.UserName.ToLowerInvariant();

        session.Store(basket);
        await session.SaveChangesAsync(cancellationToken);

        return basket;
    }

    public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
    {
        // 4. Normalize before deletion to ensure the correct record is removed
        var normalizedName = userName.ToLowerInvariant();

        session.Delete<ShoppingCart>(normalizedName);
        await session.SaveChangesAsync(cancellationToken);

        return true;
    }
}