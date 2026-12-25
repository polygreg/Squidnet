using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Admin.Users;

/// <summary>Shows all users and their access.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public class IndexModel(ApplicationDbContext db, UserManager<IdentityUser> userManager) : PageModel
{
    public IReadOnlyList<UserItem> Users { get; private set; } = [];

    public string? CurrentUserId => userManager.GetUserId(User);

    /// <summary>One row in the list of users.</summary>
    public record UserItem(string Id, string? Email, bool IsAdministrator);

    /// <summary>Loads the users with one query.</summary>
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        var administratorIds =
            from userRole in db.UserRoles
            join role in db.Roles on userRole.RoleId equals role.Id
            where role.Name == AppRoles.Administrator
            select userRole.UserId;

        Users = await db.Users
            .OrderBy(u => u.Email)
            .Select(u => new UserItem(u.Id, u.Email, administratorIds.Contains(u.Id)))
            .ToListAsync(cancellationToken);
    }
}
