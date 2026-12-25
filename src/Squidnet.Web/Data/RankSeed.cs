using Squidnet.Web.Models;

namespace Squidnet.Web.Data;

/// <summary>The Royal Navy ranks. Do not change the IDs, because personnel records refer to them.</summary>
internal static class RankSeed
{
    public static readonly Rank[] All =
    [
        Create(1, "Able Seaman", "AB", RankCategory.Rating),
        Create(2, "Leading Hand", "LH", RankCategory.Rating),
        Create(3, "Petty Officer", "PO", RankCategory.Rating),
        Create(4, "Chief Petty Officer", "CPO", RankCategory.Rating),
        Create(5, "Warrant Officer Class 2", "WO2", RankCategory.Rating),
        Create(6, "Warrant Officer Class 1", "WO1", RankCategory.Rating),
        Create(7, "Officer Cadet", "O Cdt", RankCategory.Officer),
        Create(8, "Midshipman", "Mid", RankCategory.Officer),
        Create(9, "Sub-Lieutenant", "S Lt", RankCategory.Officer),
        Create(10, "Lieutenant", "Lt", RankCategory.Officer),
        Create(11, "Lieutenant Commander", "Lt Cdr", RankCategory.Officer),
        Create(12, "Commander", "Cdr", RankCategory.Officer),
        Create(13, "Captain", "Capt", RankCategory.Officer),
        Create(14, "Commodore", "Cdre", RankCategory.Officer),
        Create(15, "Rear Admiral", "R Adm", RankCategory.Officer),
        Create(16, "Vice Admiral", "V Adm", RankCategory.Officer),
        Create(17, "Admiral", "Adm", RankCategory.Officer),
        Create(18, "Admiral of the Fleet", "Adm Fleet", RankCategory.Officer),
    ];

    /// <summary>Creates a rank. The gaps in the sort order let you add ranks later.</summary>
    private static Rank Create(int id, string name, string abbreviation, RankCategory category) =>
        new() { Id = id, Name = name, Abbreviation = abbreviation, Category = category, SortOrder = id * 10 };
}
