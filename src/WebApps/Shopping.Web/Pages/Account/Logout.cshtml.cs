using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Shopping.Web.Pages.Account; // MUST match the folder name exactly

public class LogoutModel : PageModel
{
    public async Task<IActionResult> OnGetAsync()
    {
        // This clears the cookie created during login
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // This sends the user back to the home page
        return RedirectToPage("/Index");
    }
}