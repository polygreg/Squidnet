using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Lets an administrator delete a different user.</summary>
public class DeleteModel(UserManager<IdentityUser> userManager) : UserPageModel(userManager)
{
    /// <summary>Shows the confirmation page.</summary>
    public async Task<IActionResult> OnGetAsync(string id) =>
        await FindOtherUserAsync(id) is null ? NotFound() : Page();

    /// <summary>Deletes the user.</summary>
    public async Task<IActionResult> OnPostAsync(string id)
    {
        var user = await FindOtherUserAsync(id);
        if (user is null)
        {
            return NotFound();
        }

        var result = await UserManager.DeleteAsync(user);
        if (!result.Succeeded)
        {
            ModelState.AddIdentityErrors(result);
            return Page();
        }

        this.SetStatusMessage($"{user.Email} was deleted.");
        return RedirectToPage("Index");
    }
}
