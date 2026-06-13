namespace Basket.API.Basket.StoreBasket;

using System.Security.Claims;
using Mapster;
using MediatR;
using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Builder;

public record StoreBasketRequest(ShoppingCart Cart);
// UPDATED: Include the ShoppingCart in the response so the frontend receives the discounted price!
public record StoreBasketResponse(string UserName, ShoppingCart Cart);

public class StoreBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/basket", async (StoreBasketRequest request, ISender sender, ClaimsPrincipal user) =>
        {
            // 1. Extract the name from the validated token
            var rawUserName = user.Identity?.Name
                               ?? user.FindFirst("name")?.Value
                               ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(rawUserName))
            {
                return Results.Unauthorized();
            }

            // FIXED: Force lowercase and trim spaces to ensure Redis keys line up exactly across Identity sessions
            var userName = rawUserName.ToLower().Trim();

            // 2. Safety Check: Ensure the incoming request and cart are not null
            if (request?.Cart == null)
            {
                return Results.BadRequest("Invalid basket data provided.");
            }

            // 3. Override the request Cart's UserName with the standardized token's Identity
            var cart = request.Cart;
            cart.UserName = userName;

            // 4. Send Command to MediatR pipeline
            var command = new StoreBasketCommand(cart);
            var result = await sender.Send(command);

            // FIXED: Map the dynamic, mutated cart data (with applied discounts) back into the out-bound response payload
            var response = new StoreBasketResponse(result.UserName,result.Cart);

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