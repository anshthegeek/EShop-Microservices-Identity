using Carter;
using Mapster;
using MediatR;

namespace Identity.Api.Features.Login;

// 1. DTOs: Updated to match our production contract
public record LoginRequest(string Email, string Password);

public record LoginResponse(
    string Token,
    DateTime Expiration,
    bool IsSuccess,
    string Message,
    string UserName);

public class LoginEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/login", async (LoginRequest request, ISender sender) =>
        {
            // 2. Map the Request DTO to the MediatR Command
            var command = request.Adapt<LoginCommand>();

            // 3. Send to LoginHandler
            var result = await sender.Send(command);

            // 4. Map the Result back to our Response DTO
            var response = result.Adapt<LoginResponse>();

            // 5. Logic Check: If login failed, return 401 Unauthorized with the message.
            // If it succeeded, return 200 OK.
            return result.IsSuccess
                ? Results.Ok(response)
                : Results.Json(response, statusCode: StatusCodes.Status401Unauthorized);
        })
        .WithName("Login")
        .Produces<LoginResponse>(StatusCodes.Status200OK)
        .Produces<LoginResponse>(StatusCodes.Status401Unauthorized)
        .WithSummary("Login User")
        .WithDescription("Authenticates user and returns a JWT token with user metadata.");
    }
}