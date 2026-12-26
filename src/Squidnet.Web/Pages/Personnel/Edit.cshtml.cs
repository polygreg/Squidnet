using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;
using Squidnet.Web.Models;
using Squidnet.Web.Services;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>Changes a personnel record.</summary>
public class EditModel(ApplicationDbContext db, PhotoProcessor photoProcessor) : PersonnelFormPageModel(db, photoProcessor)
{
    /// <summary>Shows the current data of the record.</summary>
    public async Task<IActionResult> OnGetAsync(int id, CancellationToken cancellationToken)
    {
        var record = await LoadAsync(id, cancellationToken);
        if (record is null)
        {
            return NotFound();
        }

        Input = new InputModel
        {
            FirstName = record.FirstName,
            LastName = record.LastName,
            RankId = record.RankId,
            Nickname = record.Nickname,
            AlsoKnownAs = record.AlsoKnownAs,
            SpecialSkills = record.SpecialSkills,
            RowVersion = record.RowVersion
        };
        return Page();
    }

    /// <summary>Saves all changes to the record and its photos in one transaction.</summary>
    public async Task<IActionResult> OnPostAsync(int id, CancellationToken cancellationToken)
    {
        var record = await LoadAsync(id, cancellationToken);
        if (record is null)
        {
            return NotFound();
        }

        ValidateRank();
        if (!ModelState.IsValid)
        {
            return Page();
        }

        record.FirstName = Input.FirstName;
        record.LastName = Input.LastName;
        record.RankId = Input.RankId!.Value;
        record.Nickname = Input.Nickname;
        record.AlsoKnownAs = Input.AlsoKnownAs;
        record.SpecialSkills = Input.SpecialSkills;

        // This makes EF Core update the row, and thus examine the row version, also if only the photos changed.
        Db.Entry(record).Property(r => r.ModifiedUtc).IsModified = true;
        Db.Entry(record).Property(r => r.RowVersion).OriginalValue = Input.RowVersion;

        RemovePhotos(id);
        AddUploadedPhotos(record);
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await Db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty,
                "A different user changed or deleted this record after you opened it. Your changes are not saved. Open the record again, then make your changes.");
            return Page();
        }

        this.SetStatusMessage($"{record.FirstName} {record.LastName} was changed.");
        return RedirectToPage("Details", new { id });
    }

    /// <summary>Loads the record, the rank list and the IDs of the photos. It does not load the image data.</summary>
    private async Task<PersonnelRecord?> LoadAsync(int id, CancellationToken cancellationToken)
    {
        await LoadRankOptionsAsync(cancellationToken);

        CurrentProfilePhotoId = await Db.ProfilePhotos
            .Where(p => p.PersonnelRecordId == id)
            .Select(p => (Guid?)p.Id)
            .SingleOrDefaultAsync(cancellationToken);

        CurrentAdditionalPhotoIds = await Db.AdditionalPhotos
            .Where(p => p.PersonnelRecordId == id)
            .OrderBy(p => p.CreatedUtc).ThenBy(p => p.Id)
            .Select(p => p.Id)
            .ToListAsync(cancellationToken);

        return await Db.Personnel.SingleOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    /// <summary>
    /// Marks the selected photos for deletion. A new profile photo also replaces the current one.
    /// EF Core needs only the keys to delete, thus this does not load the image data.
    /// </summary>
    private void RemovePhotos(int recordId)
    {
        if (CurrentProfilePhotoId is { } profilePhotoId && (Input.RemoveProfilePhoto || Input.ProfilePhoto is not null))
        {
            Db.Entry(new ProfilePhoto { Id = profilePhotoId, PersonnelRecordId = recordId }).State = EntityState.Deleted;
        }

        foreach (var photoId in CurrentAdditionalPhotoIds.Intersect(Input.RemovePhotoIds))
        {
            Db.Entry(new AdditionalPhoto { Id = photoId, PersonnelRecordId = recordId }).State = EntityState.Deleted;
        }
    }
}
