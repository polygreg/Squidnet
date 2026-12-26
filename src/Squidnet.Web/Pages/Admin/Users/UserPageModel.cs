using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Shared base for pages that change one user.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public abstract class UserPageModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    protected UserManager<IdentityUser> UserManager { get; } = userManager;

    public string? Email { get; private set; }

    /// <summary>
    /// Finds the user to change. It does not permit administrators to change themselves,
    /// so that they do not remove their own access by accident.
    /// </summary>
    protected async Task<IdentityUser?> FindOtherUserAsync(string id)
    {
        if (id == UserManager.GetUserId(User))
        {
            return null;
        }

        var user = await UserManager.FindByIdAsync(id);
        Email = user?.Email;
        return user;
    }

    /// <summary>
    /// Finds a different user and changes it. All parts of the change are saved, or none of them.
    /// It shows the list of users after a success, or the errors on the same page.
    /// </summary>
    /// <param name="id">The ID of the user.</param>
    /// <param name="change">The change to make.</param>
    /// <param name="completedAction">The word for the message, for example "deleted".</param>
    /// <param name="cancellationToken">Stops the operation.</param>
    protected async Task<IActionResult> ChangeOtherUserAsync(
        string id, Func<IdentityUser, Task<IdentityResult>> change, string completedAction, CancellationToken cancellationToken)
    {
        var isFound = false;
        var result = await db.ChangeUserAndKeepAdministratorAsync(
            async () =>
            {
                var user = await FindOtherUserAsync(id);
                isFound = user is not null;
                return user is null ? IdentityResult.Failed() : await change(user);
            },
            cancellationToken);

        if (!isFound)
        {
            return NotFound();
        }

        if (!result.Succeeded)
        {
            ModelState.AddIdentityErrors(result);
            return Page();
        }

        this.SetStatusMessage($"{Email} was {completedAction}.");
        return RedirectToPage("Index");
    }
}
