using Refit;
using System.Net;
using Shopping.Web.Models.Basket;
using Microsoft.AspNetCore.Http;

namespace Shopping.Web.Services;

public interface IBasketService
{
    // --- API Methods (Refit auto-generated) ---
    // REMOVED {userName} because the API identifies 'mohan' via the Token

    [Get("/basket-service/basket")]
    Task<GetBasketResponse> GetBasket();

    [Post("/basket-service/basket")]
    Task<StoreBasketResponse> StoreBasket(StoreBasketRequest request);

    [Delete("/basket-service/basket")]
    Task<DeleteBasketResponse> DeleteBasket();

    [Post("/basket-service/basket/checkout")]
    Task<CheckoutBasketResponse> CheckoutBasket(CheckoutBasketRequest request);

    // --- Default Interface Method ---

    public async Task<ShoppingCartModel> LoadUserBasket(IHttpContextAccessor httpContextAccessor)
    {
        // We still get the name just for local fallback, but we don't send it in the URL
        var userName = httpContextAccessor.HttpContext?.User?.Identity?.Name ?? "guest";

        try
        {
            // 2. Call the API (No parameters needed, TokenHandler sends the identity)
            var getBasketResponse = await GetBasket();

            // 3. Return the Cart object
            return getBasketResponse?.Cart ?? new ShoppingCartModel { UserName = userName };
        }
        catch (ApiException apiException) when (apiException.StatusCode == HttpStatusCode.NotFound)
        {
            return new ShoppingCartModel
            {
                UserName = userName,
                Items = new List<ShoppingCartItemModel>()
            };
        }
        catch (Exception)
        {
            return new ShoppingCartModel { UserName = userName, Items = new() };
        }
    }
}