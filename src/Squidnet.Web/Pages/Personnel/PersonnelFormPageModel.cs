using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;
using Squidnet.Web.Models;
using Squidnet.Web.Services;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>Shared base for the Create and Edit pages. The _PersonnelForm partial shows its data.</summary>
[Authorize(Roles = AppRoles.Administrator)]
public abstract class PersonnelFormPageModel(ApplicationDbContext db, PhotoProcessor photoProcessor) : PageModel
{
    protected ApplicationDbContext Db { get; } = db;

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public IReadOnlyList<SelectListItem> RankOptions { get; private set; } = [];

    public Guid? CurrentProfilePhotoId { get; protected set; }

    public IReadOnlyList<Guid> CurrentAdditionalPhotoIds { get; protected set; } = [];

    /// <summary>The data in the form.</summary>
    public class InputModel
    {
        [Required, StringLength(PersonnelRecord.NameLength), Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Required, StringLength(PersonnelRecord.NameLength), Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Select a rank."), Display(Name = "Rank")]
        public int? RankId { get; set; }

        [StringLength(PersonnelRecord.NameLength)]
        public string? Nickname { get; set; }

        [StringLength(PersonnelRecord.NameLength), Display(Name = "AKA (also known as)")]
        public string? AlsoKnownAs { get; set; }

        [StringLength(PersonnelRecord.SkillsLength), Display(Name = "Special skills")]
        public string? SpecialSkills { get; set; }

        [PhotoUpload, Display(Name = "Profile photo")]
        public IFormFile? ProfilePhoto { get; set; }

        // Nullable, because MVC makes a non-nullable property mandatory.
        [PhotoUpload(maxFiles: 4), Display(Name = "Additional photos")]
        public List<IFormFile>? AdditionalPhotos { get; set; }

        [Display(Name = "Remove the profile photo")]
        public bool RemoveProfilePhoto { get; set; }

        public List<Guid> RemovePhotoIds { get; set; } = [];

        public byte[]? RowVersion { get; set; }
    }

    /// <summary>Loads the ranks for the list in the form.</summary>
    protected async Task LoadRankOptionsAsync(CancellationToken cancellationToken) =>
        RankOptions = await Db.GetRankOptionsAsync(cancellationToken);

    /// <summary>Adds an error if the rank is not in the list. Load the ranks before you use this.</summary>
    protected void ValidateRank()
    {
        if (Input.RankId is not null && !RankOptions.Any(o => o.Value == $"{Input.RankId}"))
        {
            ModelState.AddModelError("Input.RankId", "Select a rank.");
        }
    }

    /// <summary>
    /// Makes photo entities from the uploaded files, and adds them to the record.
    /// It adds a model error for each file that is not a permitted image.
    /// </summary>
    protected void AddUploadedPhotos(PersonnelRecord record)
    {
        if (Input.ProfilePhoto is not null
            && CreatePhoto<ProfilePhoto>(Input.ProfilePhoto, "Input.ProfilePhoto") is { } profilePhoto)
        {
            record.ProfilePhoto = profilePhoto;
        }

        foreach (var file in Input.AdditionalPhotos ?? [])
        {
            if (CreatePhoto<AdditionalPhoto>(file, "Input.AdditionalPhotos") is { } photo)
            {
                record.AdditionalPhotos.Add(photo);
            }
        }
    }

    /// <summary>Processes one uploaded file into a photo entity.</summary>
    private TPhoto? CreatePhoto<TPhoto>(IFormFile file, string modelStateKey)
        where TPhoto : PhotoBase, new()
    {
        using var stream = file.OpenReadStream();
        var content = photoProcessor.Process(stream);
        if (content is null)
        {
            ModelState.AddModelError(modelStateKey, $"{Path.GetFileName(file.FileName)} is not a JPEG, PNG or WebP photo, or it is too large.");
            return null;
        }

        return new TPhoto { Content = content, ContentType = PhotoProcessor.OutputContentType };
    }
}
