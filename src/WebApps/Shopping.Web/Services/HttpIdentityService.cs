
/*
using RegisterRequest = Shopping.Web.Models.Identity.RegisterRequest;
using LoginRequest = Shopping.Web.Models.Identity.LoginRequest;
using LoginResponse = Shopping.Web.Models.Identity.LoginResponse;
using RegisterResponse = Shopping.Web.Models.Identity.RegisterResponse;
namespace Shopping.Web.Services;

public class IdentityService(HttpClient httpClient) : IIdentityService
{
    public async Task<LoginResponse> Login(LoginRequest request)
    {
        // This sends the Email/Password to your Identity Microservice
        var response = await httpClient.PostAsJsonAsync("identity/auth/login", request);

        if (!response.IsSuccessStatusCode)
        {
            // Return a failed response if credentials are wrong or server is down
            return new LoginResponse(false, string.Empty, string.Empty);
        }

        // Return the JWT token and Username back to the caller
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return result ?? new LoginResponse(false, string.Empty, string.Empty);
    }

    public async Task<RegisterResponse> Register(RegisterRequest request)
    {
        var response = await httpClient.PostAsJsonAsync("identity/auth/register", request);

        if (!response.IsSuccessStatusCode)
        {
            return new RegisterResponse(false, "Registration failed.");
        }

        return new RegisterResponse(true, "User created successfully.");
    }
} 
*/