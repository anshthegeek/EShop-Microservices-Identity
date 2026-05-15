using System.Security.Claims;


namespace Basket.API.Basket.CheckoutBasket;

public record CheckoutBasketRequest(BasketCheckoutDto BasketCheckoutDto);
public record CheckoutBasketResponse(bool IsSuccess);

public class CheckoutBasketEndpoints : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Added 'ClaimsPrincipal user' to the parameters to access the Token
        app.MapPost("/basket/checkout", async (CheckoutBasketRequest request, ISender sender, ClaimsPrincipal user) =>
        {
            // 1. SECURE EXTRACTION: Get the name from the token claims
            // This checks the standard 'Name' claim, then 'NameIdentifier' (sub)
            var userName = user.Identity?.Name
                           ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                           ?? user.FindFirst("sub")?.Value;

            // 2. SECURITY CHECK: If the user is not authenticated, block them
            if (string.IsNullOrEmpty(userName))
            {
                return Results.Unauthorized();
            }

            // 3. NORMALIZATION: Convert to lowercase to match database standards
            var normalizedUserName = userName.ToLowerInvariant();

            // 4. VALIDATION: Ensure the body is present
            if (request?.BasketCheckoutDto == null)
            {
                return Results.BadRequest("Checkout data is required.");
            }

            // 5. SECURITY OVERRIDE: Force the authenticated name onto the DTO
            // This prevents "User A" from checking out "User B's" basket.
            request.BasketCheckoutDto.UserName = normalizedUserName;

            // 6. PROCESS: Map to Command and Send
            var command = new CheckoutBasketCommand(request.BasketCheckoutDto);
            var result = await sender.Send(command);

            var response = result.Adapt<CheckoutBasketResponse>();

            return Results.Ok(response);
        })
        .WithName("CheckoutBasket")
        .Produces<CheckoutBasketResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status401Unauthorized)
        .WithSummary("Checkout Basket")
        .WithDescription("Securely checkout the authenticated user's basket")
        .RequireAuthorization(); // CRITICAL: Only allowed for logged-in users
    }
}