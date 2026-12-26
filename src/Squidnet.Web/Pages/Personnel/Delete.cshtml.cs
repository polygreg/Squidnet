using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>Deletes a personnel record.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public class DeleteModel(ApplicationDbContext db) : PageModel
{
    public string FullName { get; private set; } = "";

    /// <summary>Shows the confirmation page.</summary>
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken) =>
        await LoadNameAsync(id, cancellationToken) ? Page() : NotFound();

    /// <summary>Deletes the record. The database also deletes its photos (cascade delete).</summary>
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        if (!await LoadNameAsync(id, cancellationToken))
        {
            return NotFound();
        }

        await db.Personnel.Where(r => r.Id == id).ExecuteDeleteAsync(cancellationToken);

        this.SetStatusMessage($"{FullName} was deleted.");
        return RedirectToPage("Index");
    }

    /// <summary>Loads the name of the person. It returns false if the record does not exist.</summary>
    private async Task<bool> LoadNameAsync(int id, CancellationToken cancellationToken)
    {
        var name = await db.Personnel
            .Where(r => r.Id == id)
            .Select(r => r.FirstName + " " + r.LastName)
            .SingleOrDefaultAsync(cancellationToken);

        FullName = name ?? "";
        return name is not null;
    }
}
