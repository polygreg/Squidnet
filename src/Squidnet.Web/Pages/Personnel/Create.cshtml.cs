using Microsoft.AspNetCore.Mvc;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;
using Squidnet.Web.Models;
using Squidnet.Web.Services;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>Creates a personnel record.</summary>
public class CreateModel(ApplicationDbContext db, PhotoProcessor photoProcessor) : PersonnelFormPageModel(db, photoProcessor)
{
    /// <summary>Shows an empty form.</summary>
    public Task OnGetAsync(CancellationToken cancellationToken) => LoadRankOptionsAsync(cancellationToken);

    /// <summary>Saves the new record and its photos.</summary>
    public async Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        await LoadRankOptionsAsync(cancellationToken);
        ValidateRank();
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var record = new PersonnelRecord
        {
            FirstName = Input.FirstName,
            LastName = Input.LastName,
            RankId = Input.RankId!.Value,
            Nickname = Input.Nickname,
            AlsoKnownAs = Input.AlsoKnownAs,
            SpecialSkills = Input.SpecialSkills
        };

        AddUploadedPhotos(record);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        Db.Personnel.Add(record);
        await Db.SaveChangesAsync(cancellationToken);

        this.SetStatusMessage($"{record.FirstName} {record.LastName} was added.");
        return RedirectToPage("Details", new { id = record.Id });
    }
}
