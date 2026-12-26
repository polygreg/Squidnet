using System.ComponentModel.DataAnnotations;

namespace Squidnet.Web.Models;

/// <summary>One member of the Bloopy Junior Navy.</summary>
public class PersonnelRecord
{
    public const int NameLength = 100;
    public const int SkillsLength = 2000;

    public int Id { get; set; }

    [MaxLength(NameLength)]
    public required string FirstName { get; set; }

    [MaxLength(NameLength)]
    public required string LastName { get; set; }

    [MaxLength(NameLength)]
    public string? Nickname { get; set; }

    [MaxLength(NameLength)]
    public string? AlsoKnownAs { get; set; }

    [MaxLength(SkillsLength)]
    public string? SpecialSkills { get; set; }

    public int RankId { get; set; }

    public Rank? Rank { get; set; }

    public ProfilePhoto? ProfilePhoto { get; set; }

    public ICollection<AdditionalPhoto> AdditionalPhotos { get; } = [];

    public DateTime CreatedUtc { get; set; }

    public DateTime ModifiedUtc { get; set; }

    /// <summary>Concurrency token. It prevents one user from overwriting the changes of a different user.</summary>
    [Timestamp]
    public byte[]? RowVersion { get; set; }
}
