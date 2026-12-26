using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Squidnet.Web.Data;
using Squidnet.Web.Infrastructure;

namespace Squidnet.Web.Pages.Personnel;

/// <summary>The sort options for the personnel list.</summary>
public enum PersonnelSort
{
    [Display(Name = "Name")]
    Name,

    [Display(Name = "Senior rank first")]
    SeniorFirst,

    [Display(Name = "Junior rank first")]
    JuniorFirst,

    [Display(Name = "Last change")]
    LastChange
}

/// <summary>Shows the personnel list with search, filter, sort and pages.</summary>
public class IndexModel(ApplicationDbContext db) : PageModel
{
    private const int PageSize = 20;

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Rank")]
    public int? RankId { get; set; }

    [BindProperty(SupportsGet = true), Display(Name = "Sort by")]
    public PersonnelSort Sort { get; set; }

    [BindProperty(SupportsGet = true)]
    public int PageNumber { get; set; } = 1;

    public IReadOnlyList<SelectListItem> RankOptions { get; private set; } = [];

    public PagedList<PersonItem> People { get; private set; } = null!;

    /// <summary>One row in the list.</summary>
    public record PersonItem(
        int Id, string FirstName, string LastName, string RankName, string? Nickname, string? AlsoKnownAs, Guid? ProfilePhotoId);

    /// <summary>Loads one page of the list.</summary>
    public async Task OnGetAsync(CancellationToken cancellationToken)
    {
        RankOptions = await db.GetRankOptionsAsync(cancellationToken);

        var query = db.Personnel.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var search = Search.Trim();
            query = query.Where(r =>
                (r.FirstName + " " + r.LastName).Contains(search)
                || r.Nickname!.Contains(search)
                || r.AlsoKnownAs!.Contains(search)
                || r.SpecialSkills!.Contains(search));
        }

        if (RankId is not null)
        {
            query = query.Where(r => r.RankId == RankId);
        }

        var sorted = Sort switch
        {
            PersonnelSort.SeniorFirst => query.OrderByDescending(r => r.Rank!.SortOrder).ThenBy(r => r.LastName),
            PersonnelSort.JuniorFirst => query.OrderBy(r => r.Rank!.SortOrder).ThenBy(r => r.LastName),
            PersonnelSort.LastChange => query.OrderByDescending(r => r.ModifiedUtc),
            _ => query.OrderBy(r => r.LastName)
        };

        var items = sorted
            .ThenBy(r => r.FirstName)
            .ThenBy(r => r.Id)
            .Select(r => new PersonItem(
                r.Id, r.FirstName, r.LastName, r.Rank!.Name, r.Nickname, r.AlsoKnownAs, (Guid?)r.ProfilePhoto!.Id));

        People = await items.ToPagedListAsync(PageNumber, PageSize, cancellationToken);
    }
}
