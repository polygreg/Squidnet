using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Squidnet.Web.Data;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Lets an administrator delete a different user.</summary>
public class DeleteModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : UserPageModel(db, userManager)
{
    /// <summary>Shows the confirmation page.</summary>
    public async Task<IActionResult> OnGetAsync(string id) =>
        await FindOtherUserAsync(id) is null ? NotFound() : Page();

    /// <summary>Deletes the user.</summary>
    public Task<IActionResult> OnPostAsync(string id, CancellationToken cancellationToken) =>
        ChangeOtherUserAsync(id, UserManager.DeleteAsync, "deleted", cancellationToken);
}
