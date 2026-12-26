using System.ComponentModel.DataAnnotations;

namespace Squidnet.Web.Models;

/// <summary>The main groups of Royal Navy ranks.</summary>
public enum RankCategory
{
    Rating = 0,
    Officer = 1
}

/// <summary>A Royal Navy rank. This is lookup data that a migration adds to the database.</summary>
public class Rank
{
    public int Id { get; set; }

    [MaxLength(50)]
    public required string Name { get; set; }

    [MaxLength(20)]
    public required string Abbreviation { get; set; }

    public RankCategory Category { get; set; }

    /// <summary>Seniority. A larger number is a more senior rank.</summary>
    public int SortOrder { get; set; }
}
