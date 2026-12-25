using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Squidnet.Web.Pages.Account;

/// <summary>Logs the user out. Only a POST request can do this.</summary>
[AllowAnonymous]
public class LogoutModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    /// <summary>Goes to the login page without a change to the session.</summary>
    public IActionResult OnGet() => RedirectToPage("/Account/Login");

    /// <summary>Stops the session, then goes to the login page.</summary>
    public async Task<IActionResult> OnPostAsync()
    {
        await signInManager.SignOutAsync();
        return RedirectToPage("/Account/Login");
    }
}
