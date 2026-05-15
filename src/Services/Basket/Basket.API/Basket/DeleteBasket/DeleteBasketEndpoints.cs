using System.Security.Claims;
using Mapster;
using MediatR;
using Carter;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Basket.API.Basket.DeleteBasket;

// 1. The DTO and Command definitions
public record DeleteBasketResponse(bool IsSuccess);

public class DeleteBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Route is strictly /basket - No username in URL for security
        app.MapDelete("/basket", async (ISender sender, ClaimsPrincipal user) =>
        {
            // 2. Extract the UserName from the JWT Token
            // This ensures only the logged-in user can delete their own cart
            var userName = user.Identity?.Name
                           ?? user.FindFirst("name")?.Value
                           ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userName))
            {
                // If the token is valid but doesn't have a name, it's a Bad Request
                return Results.BadRequest("User name could not be determined from the token.");
            }

            // 3. Send the command to the Handler
            var result = await sender.Send(new DeleteBasketCommand(userName));

            // 4. Map the result to the response DTO
            var response = result.Adapt<DeleteBasketResponse>();

            return Results.Ok(response);
        })
        .WithName("DeleteBasket")
        .Produces<DeleteBasketResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized) // Important because of RequireAuthorization
        .WithSummary("Delete Basket")
        .WithDescription("Securely deletes the shopping cart belonging to the authenticated user using their JWT token.")
        .RequireAuthorization(); // THIS IS THE GATEKEEPER
    }
}