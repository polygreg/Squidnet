using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Account;

/// <summary>Lets a user change their own password.</summary>
public class ChangePasswordModel(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    /// <summary>The data in the password form.</summary>
    public class InputModel
    {
        [Required, DataType(DataType.Password), Display(Name = "Current password")]
        public string CurrentPassword { get; set; } = "";

        [Required, DataType(DataType.Password), Display(Name = "New password")]
        public string NewPassword { get; set; } = "";

        [DataType(DataType.Password), Display(Name = "New password again")]
        [Compare(nameof(NewPassword), ErrorMessage = "The new passwords are not the same.")]
        public string ConfirmPassword { get; set; } = "";
    }

    /// <summary>Changes the password and keeps the user logged in. All other sessions of the user stop.</summary>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return Challenge();
        }

        var result = await userManager.ChangePasswordAsync(user, Input.CurrentPassword, Input.NewPassword);
        if (!result.Succeeded)
        {
            ModelState.AddIdentityErrors(result);
            return Page();
        }

        await signInManager.RefreshSignInAsync(user);
        this.SetStatusMessage("Your password was changed.");
        return RedirectToPage("/Personnel/Index");
    }
}
