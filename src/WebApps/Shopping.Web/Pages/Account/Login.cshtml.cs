using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using Shopping.Web.Models.Identity;

namespace Shopping.Web.Pages.Account;

public class LoginModel(IIdentityService identityService) : PageModel
{
    [BindProperty]
    public string Email { get; set; } = default!;

    [BindProperty]
    public string Password { get; set; } = default!;

    public void OnGet() => ModelState.Clear();

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        if (!ModelState.IsValid) return Page();

        try
        {
            var cleanEmail = Email?.Trim().ToLower() ?? string.Empty;
            var cleanPassword = Password?.Trim() ?? string.Empty;

            var loginRequest = new LoginRequest(cleanEmail, cleanPassword);

            // 1. Authenticate with Identity Microservice
            var result = await identityService.Login(loginRequest);

            if (result != null && result.IsSuccess)
            {
                // 2. Setup Claims
                // 2. Setup Claims
                var claims = new List<Claim>
{
       // 'Mohan' and 'mohan' use the same basket
    new Claim(ClaimTypes.Name, (result.UserName ?? cleanEmail).ToLower()),
    new Claim(ClaimTypes.Email, cleanEmail)
};

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(60)
                };

                // 3. STORE THE TOKEN 
                // Necessary for TokenHandler.cs to authorize Basket.API calls
                if (!string.IsNullOrEmpty(result.Token))
                {
                    authProperties.StoreTokens(new[]
                    {
                        new AuthenticationToken { Name = "access_token", Value = result.Token }
                    });
                }

                // 4. Sign-in locally to the Web Project
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return LocalRedirect(returnUrl ?? "/Index");
            }

            ModelState.AddModelError(string.Empty, result?.Message ?? "Invalid email or password.");
        }
        catch (Exception ex)
        {
            if (ex.Message.Contains("401") || ex.Message.Contains("Unauthorized") || ex.Message.Contains("400"))
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "The security service is currently unreachable.");
            }
        }

        return Page();
    }
}   