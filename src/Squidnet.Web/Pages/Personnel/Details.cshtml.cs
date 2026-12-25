using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Data;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>Shows one personnel record and its photos.</summary>
public class DetailsModel(ApplicationDbContext db) : PageModel
{
    public PersonDetails Person { get; private set; } = null!;

    /// <summary>The data on the page. It contains the photo IDs, but not the image data.</summary>
    public record PersonDetails(
        int Id,
        string FirstName,
        string LastName,
        string RankName,
        string? Nickname,
        string? AlsoKnownAs,
        string? SpecialSkills,
        DateTime ModifiedUtc,
        Guid? ProfilePhotoId,
        IReadOnlyList<Guid> AdditionalPhotoIds);

    /// <summary>Loads the record.</summary>
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var person = await db.Personnel
            .Where(r => r.Id == id)
            .Select(r => new PersonDetails(
                r.Id,
                r.FirstName,
                r.LastName,
                r.Rank!.Name,
                r.Nickname,
                r.AlsoKnownAs,
                r.SpecialSkills,
                r.ModifiedUtc,
                (Guid?)r.ProfilePhoto!.Id,
                r.AdditionalPhotos.OrderBy(p => p.CreatedUtc).ThenBy(p => p.Id).Select(p => p.Id).ToList()))
            .SingleOrDefaultAsync(cancellationToken);

        if (person is null)
        {
            return NotFound();
        }

        Person = person;
        return Page();
    }
}
