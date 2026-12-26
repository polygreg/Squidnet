using System.ComponentModel.DataAnnotations;

namespace Squidnet.Web.Models;

/// <summary>
/// Common data for all photo tables. Photos are in their own tables so that queries for
/// personnel records do not load the image data.
/// </summary>
public abstract class PhotoBase
{
    /// <summary>A photo never changes after it is saved, thus the ID is also a safe HTTP ETag.</summary>
    public Guid Id { get; set; }

    public int PersonnelRecordId { get; set; }

    /// <summary>The image data (varbinary(max)).</summary>
    public byte[] Content { get; set; } = [];

    [MaxLength(50)]
    public string ContentType { get; set; } = "";

    public DateTime CreatedUtc { get; set; }
}

/// <summary>The one profile photo of a personnel record.</summary>
public class ProfilePhoto : PhotoBase;

/// <summary>One of many more photos of a personnel record.</summary>
public class AdditionalPhoto : PhotoBase;
