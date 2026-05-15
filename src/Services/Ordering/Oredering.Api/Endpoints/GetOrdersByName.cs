using Ordering.Application.Orders.Queries.GetOrdersByName; 
using System.Security.Claims;

namespace Oredering.Api.Endpoints;

// - Automatically extracts the OrderName from the logged-in user's Token.
// - Constructs a GetOrdersByNameQuery with that name.
// - Retrieves and returns the matching orders from the OrderDb.

public record GetOrdersByNameResponse(IEnumerable<OrderDto> Orders);

public class GetOrdersByName : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Using "/orders" without a name in the URL because we get it from the Token
        app.MapGet("/orders", async (ClaimsPrincipal user, ISender sender) =>
        {
            // Extract the 'name' claim (e.g., "gwen" or "stacy") we configured in Program.cs
            var userName = user.Identity?.Name;

            if (string.IsNullOrEmpty(userName))
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetOrdersByNameQuery(userName));

            var response = result.Adapt<GetOrdersByNameResponse>();

            return Results.Ok(response);
        })
        .WithName("GetOrdersByName")
        .Produces<GetOrdersByNameResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Get User Orders")
        .WithDescription("Retrieves all orders associated with the authenticated user's name.")
        .RequireAuthorization(); // Crucial: Rejects any request without a valid JWT
    }
}