using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Squidnet.Web.Pages.Account;

/// <summary>Lets a user log in with an email address and a password.</summary>
[AllowAnonymous]
public class LoginModel(SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    /// <summary>The data in the login form.</summary>
    public class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";

        [Display(Name = "Keep me logged in")]
        public bool RememberMe { get; set; }
    }

    /// <summary>Shows the form, or goes to the app if the user is already logged in.</summary>
    public IActionResult OnGet() => User.Identity?.IsAuthenticated == true ? RedirectToReturnUrl() : Page();

    /// <summary>Does the login. The error message is the same for all failures, to protect user names.</summary>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var result = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            return RedirectToReturnUrl();
        }

        ModelState.AddModelError(string.Empty, "The login was not successful. Examine the email address and the password. After too many attempts, wait 5 minutes.");
        return Page();
    }

    /// <summary>Goes to the initial page. It does not permit URLs of other sites.</summary>
    private IActionResult RedirectToReturnUrl() =>
        Url.IsLocalUrl(ReturnUrl) ? LocalRedirect(ReturnUrl) : RedirectToPage("/Personnel/Index");
}
