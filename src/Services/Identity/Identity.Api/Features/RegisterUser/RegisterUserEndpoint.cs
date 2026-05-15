namespace Identity.Api.Features.RegisterUser;

// 1. Define Request/Response DTOs
public record RegisterUserRequest(string FullName, string Email, string Password, string Role);

// Ensure this has both IsSuccess and Message to match the Handler Result
public record RegisterUserResponse(bool IsSuccess, string Message);

public class RegisterUserEndpoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/register", async (RegisterUserRequest request, ISender sender, HttpContext context) =>
        {
            // --- STARTUP SECURITY LOGIC ---
            // We allow "Patient" registration for everyone.
            // "Doctor" or "Admin" roles require an existing Admin to be logged in.

            bool isStaffRole = request.Role == "Doctor" || request.Role == "Admin";

            if (isStaffRole)
            {
                // During initial setup, you can comment out this 'if' block to create your first Admin.
                // Once created, uncomment it to secure your Appointment System.
                if (!context.User.Identity!.IsAuthenticated || !context.User.IsInRole("Admin"))
                {
                    return Results.Json(new RegisterUserResponse(false,
                        "Only Administrators can create Doctor or Admin accounts."),
                        statusCode: 403);
                }
            }

            // --- EXECUTION ---
            // 1. Map DTO to Command
            var command = request.Adapt<RegisterUserCommand>();

            // 2. Send to Handler
            var result = await sender.Send(command);

            // 3. Map Result to Response
            var response = result.Adapt<RegisterUserResponse>();

            // 4. Return appropriate status code
            return result.IsSuccess
                ? Results.Created($"/auth/register", response)
                : Results.BadRequest(response);
        })
        .WithName("RegisterUser")
        .AllowAnonymous() // Allow non-logged-in users to reach the endpoint (for Patient registration)
        .Produces<RegisterUserResponse>(StatusCodes.Status201Created)
        .Produces<RegisterUserResponse>(StatusCodes.Status400BadRequest)
        .Produces<RegisterUserResponse>(StatusCodes.Status403Forbidden)
        .WithSummary("Registers users. Staff roles (Doctor/Admin) require Admin authorization.");
    }
}