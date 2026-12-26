using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Lets an administrator change the access or the password of a different user.</summary>
public class EditModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : UserPageModel(db, userManager)
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    /// <summary>The data in the form.</summary>
    public class InputModel
    {
        [Display(Name = "Administrator (can change records and users)")]
        public bool IsAdministrator { get; set; }

        [DataType(DataType.Password), Display(Name = "New password")]
        public string? NewPassword { get; set; }
    }

    /// <summary>Shows the current access of the user.</summary>
    public async Task<IActionResult> OnGetAsync(string id)
    {
        var user = await FindOtherUserAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        Input.IsAdministrator = await UserManager.IsInRoleAsync(user, AppRoles.Administrator);
        return Page();
    }

    /// <summary>Saves the changes. The new security stamp makes open sessions of the user use the new access.</summary>
    public async Task<IActionResult> OnPostAsync(string id, CancellationToken cancellationToken)
    {
        // The form cannot send invalid data, thus this is an incorrect or changed request.
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        return await ChangeOtherUserAsync(id, ApplyInputAsync, "changed", cancellationToken);
    }

    /// <summary>Changes the password and the role of the user, if they are different.</summary>
    private async Task<IdentityResult> ApplyInputAsync(IdentityUser user)
    {
        if (!string.IsNullOrEmpty(Input.NewPassword))
        {
            var token = await UserManager.GeneratePasswordResetTokenAsync(user);
            var passwordResult = await UserManager.ResetPasswordAsync(user, token, Input.NewPassword);
            if (!passwordResult.Succeeded)
            {
                return passwordResult;
            }
        }

        if (Input.IsAdministrator == await UserManager.IsInRoleAsync(user, AppRoles.Administrator))
        {
            return IdentityResult.Success;
        }

        var roleResult = Input.IsAdministrator
            ? await UserManager.AddToRoleAsync(user, AppRoles.Administrator)
            : await UserManager.RemoveFromRoleAsync(user, AppRoles.Administrator);

        return roleResult.Succeeded ? await UserManager.UpdateSecurityStampAsync(user) : roleResult;
    }
}
