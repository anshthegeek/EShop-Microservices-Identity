namespace Basket.API.Basket.StoreBasket;

using System.Security.Claims;
using Mapster;
using MediatR;
using Carter;
public record StoreBasketRequest(ShoppingCart Cart);
public record StoreBasketResponse(string UserName);

public class StoreBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/basket", async (StoreBasketRequest request, ISender sender, ClaimsPrincipal user) =>
        {
            // 1. Extract the name from the validated token
            // We check the mapped Identity name, 'name' claim, and 'sub' as a fallback
            var userName = user.Identity?.Name
                           ?? user.FindFirst("name")?.Value
                           ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userName))
            {
                return Results.Unauthorized();
            }

            // 2. Safety Check: Ensure the incoming request and cart are not null
            if (request?.Cart == null)
            {
                return Results.BadRequest("Invalid basket data provided.");
            }

            // 3. Override the request Cart's UserName with the token's Identity
            var cart = request.Cart;
            cart.UserName = userName;

            // 4. Send Command
            var command = new StoreBasketCommand(cart);
            var result = await sender.Send(command);

            var response = result.Adapt<StoreBasketResponse>();
            return Results.Created($"/basket/{response.UserName}", response);
        })
        .WithName("StoreBasket")
        .Produces<StoreBasketResponse>(StatusCodes.Status201Created)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Store Basket")
        .WithDescription("Store Basket")
        .RequireAuthorization(); // Lock the door - ensures token is validated
    }
}                                                                                               