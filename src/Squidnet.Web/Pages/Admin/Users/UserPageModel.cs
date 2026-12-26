using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Shared base for pages that change one user.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public abstract class UserPageModel(UserManager<IdentityUser> userManager) : PageModel
{
    protected UserManager<IdentityUser> UserManager { get; } = userManager;

    public string? Email { get; private set; }

    /// <summary>
    /// Finds the user to change. It does not permit administrators to change themselves,
    /// thus there is always a minimum of one administrator.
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
}
