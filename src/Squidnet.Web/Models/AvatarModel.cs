using System.Globalization;

namespace Squidnet.Web.Models;

/// <summary>Data for the _Avatar partial. It shows the profile photo, or the initials if there is no photo.</summary>
public record AvatarModel(Guid? PhotoId, string FirstName, string LastName, string CssClass = "")
{
    /// <summary>The first letter of each name.</summary>
    public string Initials => StringInfo.GetNextTextElement(FirstName) + StringInfo.GetNextTextElement(LastName);
}
