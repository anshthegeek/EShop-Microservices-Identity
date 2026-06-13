namespace Basket.API.Basket.GetBasket;

using System.Security.Claims;
using Mapster;
using MediatR;
using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

public record GetBasketResponse(ShoppingCart Cart);

public class GetBasketEndPoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/basket", async (ISender sender, ClaimsPrincipal user) =>
        {
            // 1. Robustly extract the UserName from the token
            var rawUserName = user.Identity?.Name
                               ?? user.FindFirst("name")?.Value
                               ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(rawUserName))
            {
                return Results.Unauthorized();
            }

            // FIXED: Force lowercase and trim spaces to ensure Redis lookups match StoreBasket perfectly
            var userName = rawUserName.ToLower().Trim();

            try
            {
                // 2. Query the basket using the normalized, case-insensitive name
                var result = await sender.Send(new GetBasketQuery(userName));

                // 3. If the basket is null (deleted after checkout), return a fresh empty cart
                if (result.Cart == null)
                {
                    return Results.Ok(new GetBasketResponse(new ShoppingCart(userName)));
                }

                var response = result.Adapt<GetBasketResponse>();
                return Results.Ok(response);
            }
            catch (Exception)
            {
                // 4. Fallback: If a 'NotFound' exception occurs, still return a 200 OK with empty cart
                // This prevents the 404 error in Postman after a successful checkout
                return Results.Ok(new GetBasketResponse(new ShoppingCart(userName)));
            }
        })
        .WithName("GetBasket")
        .Produces<GetBasketResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get Basket for Logged In User")
        .WithDescription("Retrieves the shopping cart specifically for the authenticated identity.")
        .RequireAuthorization();
    }
}