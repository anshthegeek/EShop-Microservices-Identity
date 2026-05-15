using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Services;
using Shopping.Web.Models.Identity;

namespace Shopping.Web.Pages.Account;

public class RegisterModel(IIdentityService identityService) : PageModel
{
    [BindProperty]
    public RegisterRequest RegisterData { get; set; } = new();

    // Property used to display the context on the UI
    public string CurrentRole { get; set; } = "Patient";

    public void OnGet(string? role)
    {
        ModelState.Clear();
        // Capture role from URL (e.g., /Account/Register?role=Doctor)
        CurrentRole = !string.IsNullOrEmpty(role) ? role : "Patient";
    }

    public async Task<IActionResult> OnPostAsync(string? role)
    {
        CurrentRole = !string.IsNullOrEmpty(role) ? role : "Patient";

        if (!ModelState.IsValid) return Page();

        try
        {
            RegisterData.Email = RegisterData.Email?.Trim().ToLower() ?? string.Empty;
            RegisterData.FullName = RegisterData.FullName?.Trim() ?? string.Empty;
            RegisterData.Password = RegisterData.Password?.Trim() ?? string.Empty;
            RegisterData.Role = CurrentRole;

            // 3. API CALL
            var result = await identityService.Register(RegisterData);

            if (result != null && result.IsSuccess)
            {
                return RedirectToPage("Login");
            }

            // 4. API returned a result but IsSuccess is false
            ModelState.AddModelError(string.Empty, result?.Message ?? "Email already exists.");
        }
        catch (Refit.ApiException ex)
        {
            // 5. This catches errors like 400 or 409 from the API
            // If the API sent an error message in the body, try to show it
            ModelState.AddModelError(string.Empty, "Email already exists or invalid data.");
        }
        catch (Exception)
        {
            // 6. This catches actual connection failures (API is offline)
            ModelState.AddModelError(string.Empty, "The registration service is currently unreachable.");
        }

        return Page();
    }
}