namespace Identity.Api.Features.Login;

public record LoginResult(
    string Token,
    DateTime Expiration,
    bool IsSuccess,
    string Message,
    string UserName);

public record LoginCommand(string Email, string Password)
    : IRequest<LoginResult>;

public class LoginHandler(
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration)
    : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        // 1. Find user by email
        var user = await userManager.FindByEmailAsync(command.Email);

        // 2. Validate user and password
        // Using UtcNow for consistency across services
        if (user == null || !await userManager.CheckPasswordAsync(user, command.Password))
        {
            return new LoginResult(string.Empty, DateTime.MinValue, false, "Invalid email or password.", string.Empty);
        }

        // 3. Get User Roles
        var roles = await userManager.GetRolesAsync(user);

        // 4. Generate the JWT Token
        return GenerateJwtToken(user, roles);
    }

    private LoginResult GenerateJwtToken(ApplicationUser user, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("name", user.FullName ?? user.UserName ?? "User")
        };

        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        var jwtKey = configuration["Jwt:Key"] ?? "ThisIsADefaultSecretKeyThatIsAtLeast32CharsLong!";
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // Use UtcNow for production-grade token expiration
        var expireDays = double.TryParse(configuration["Jwt:ExpireDays"], out var days) ? days : 1;
        var expiry = DateTime.UtcNow.AddDays(expireDays);

        var token = new JwtSecurityToken(
            issuer: configuration["Jwt:Issuer"] ?? "Identity.Api",
            audience: configuration["Jwt:Audience"] ?? "eShopClients",
            claims: claims,
            expires: expiry,
            signingCredentials: creds
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResult(
            Token: tokenString,
            Expiration: expiry,
            IsSuccess: true,
            Message: "Login successful",
            UserName: user.FullName ?? user.UserName ?? "User"
        );
    }
}          