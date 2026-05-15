using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.API.Data;

public class CachedBasketRepository(IBasketRepository repository, IDistributedCache cache)
    : IBasketRepository
{
    public async Task<ShoppingCart> GetBasket(string userName, CancellationToken cancellationToken = default)
    {
        // 1. Normalize the key to match the Database and Token logic
        var normalizedName = userName.ToLowerInvariant();

        // 2. Check Redis Cache
        var cacheBasket = await cache.GetStringAsync(normalizedName, cancellationToken);
        if (!string.IsNullOrEmpty(cacheBasket))
        {
            return JsonSerializer.Deserialize<ShoppingCart>(cacheBasket)!;
        }

        // 3. Fallback to Database (Marten/Postgres)
        var basket = await repository.GetBasket(normalizedName, cancellationToken);

        // 4. Update cache ONLY if the basket is not null
        if (basket != null)
        {
            await cache.SetStringAsync(normalizedName, JsonSerializer.Serialize(basket), cancellationToken);
        }

        return basket!;
    }

    public async Task<ShoppingCart> StoreBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
    {
        // 5. Ensure the object itself has a normalized UserName before saving
        basket.UserName = basket.UserName.ToLowerInvariant();

        // Save to Database
        await repository.StoreBasket(basket, cancellationToken);

        // Save to Cache using the normalized name
        await cache.SetStringAsync(basket.UserName, JsonSerializer.Serialize(basket), cancellationToken);

        return basket;
    }

    public async Task<bool> DeleteBasket(string userName, CancellationToken cancellationToken = default)
    {
        // 6. Normalize before deleting to clear the correct cache key
        var normalizedName = userName.ToLowerInvariant();

        await repository.DeleteBasket(normalizedName, cancellationToken);
        await cache.RemoveAsync(normalizedName, cancellationToken);

        return true;
    }
}