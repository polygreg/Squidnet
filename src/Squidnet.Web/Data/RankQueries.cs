using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Squidnet.Web.Models;

namespace Squidnet.Web.Data;

/// <summary>Shared queries for the rank lookup.</summary>
public static class RankQueries
{
    /// <summary>Gets the ranks for a select list, in groups, with the most junior rank first.</summary>
    public static async Task<IReadOnlyList<SelectListItem>> GetRankOptionsAsync(this ApplicationDbContext db, CancellationToken cancellationToken)
    {
        var ratings = new SelectListGroup { Name = "Ratings" };
        var officers = new SelectListGroup { Name = "Officers" };

        var ranks = await db.Ranks.AsNoTracking().OrderBy(r => r.SortOrder).ToListAsync(cancellationToken);
        return
        [
            .. ranks.Select(r => new SelectListItem($"{r.Name} ({r.Abbreviation})", $"{r.Id}")
            {
                Group = r.Category == RankCategory.Officer ? officers : ratings
            })
        ];
    }
}
