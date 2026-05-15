namespace Identity.Api.Features.RegisterUser;

// 1. Define the Command
public record RegisterUserCommand(string FullName, string Email, string Password, string Role)
    : ICommand<RegisterUserResult>;

// 2. Define the Result
public record RegisterUserResult(bool IsSuccess, string Message = "");

// 3. The Handler
public class RegisterUserHandler(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager)
    : ICommandHandler<RegisterUserCommand, RegisterUserResult>
{
    public async Task<RegisterUserResult> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        // Check if user already exists
        var existingUser = await userManager.FindByEmailAsync(command.Email);
        if (existingUser != null)
        {
            return new RegisterUserResult(false, "Email already in use.");
        }

        // Create the user object
        var user = new ApplicationUser
        {
            UserName = command.Email,
            Email = command.Email,
            FullName = command.FullName
        };

        // Save to Database
        var result = await userManager.CreateAsync(user, command.Password);

        if (!result.Succeeded)
        {
            var error = result.Errors.FirstOrDefault()?.Description ?? "Registration failed.";
            return new RegisterUserResult(false, error);
        }

        // Handle Role Logic
        // For your Doctor Appointment System, ensure "Patient" or "Doctor" roles exist
        if (!string.IsNullOrEmpty(command.Role))
        {
            if (!await roleManager.RoleExistsAsync(command.Role))
            {
                await roleManager.CreateAsync(new IdentityRole(command.Role));
            }

            var roleResult = await userManager.AddToRoleAsync(user, command.Role);
            if (!roleResult.Succeeded)
            {
                return new RegisterUserResult(false, "User created but role assignment failed.");
            }
        }

        return new RegisterUserResult(true, "Registration successful!");
    }
}