namespace Shopping.Web.Models.Identity;

public record LoginRequest(string Email, string Password);

// UPDATED: Must match the LoginResult from the Identity API exactly
public record LoginResponse(
    string Token, 
    DateTime Expiration, 
    bool IsSuccess, 
    string Message, 
    string UserName);

public class RegisterRequest
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string Role { get; set; } = "Patient"; 
}

public record RegisterResponse(bool IsSuccess, string Message);