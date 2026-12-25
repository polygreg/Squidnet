using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Lets an administrator create a user.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public class CreateModel(UserManager<IdentityUser> userManager) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    /// <summary>The data in the form.</summary>
    public class InputModel
    {
        [Required, EmailAddress, StringLength(256)]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password), Display(Name = "Temporary password")]
        public string Password { get; set; } = "";

        [Display(Name = "Administrator (can change records and users)")]
        public bool IsAdministrator { get; set; }
    }

    /// <summary>Creates the user, and adds the role if it is necessary.</summary>
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var user = new IdentityUser { UserName = Input.Email, Email = Input.Email, EmailConfirmed = true };
        var result = await userManager.CreateAsync(user, Input.Password);
        if (result.Succeeded && Input.IsAdministrator)
        {
            result = await userManager.AddToRoleAsync(user, AppRoles.Administrator);
        }

        if (!result.Succeeded)
        {
            ModelState.AddIdentityErrors(result);
            return Page();
        }

        this.SetStatusMessage($"{user.Email} was added.");
        return RedirectToPage("Index");
    }
}
