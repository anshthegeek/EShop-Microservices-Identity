using Shopping.Web.Models.Identity;

namespace Shopping.Web.Services;

public interface IIdentityService
{
    [Post("/identity/auth/login")]
    Task<LoginResponse> Login([Body] LoginRequest request);

    [Post("/identity/auth/register")]
    Task<RegisterResponse> Register([Body] RegisterRequest request);
}   