using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Squidnet.Web.Pages;

/// <summary>Shows a message for server errors and for HTTP status codes such as 404.</summary>
[AllowAnonymous]
[IgnoreAntiforgeryToken]
[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
public class ErrorModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public int? Code { get; set; }

    public string RequestId => Activity.Current?.Id ?? HttpContext.TraceIdentifier;

    public string Heading => Code switch
    {
        StatusCodes.Status404NotFound => "Page not found",
        StatusCodes.Status413PayloadTooLarge => "Upload too large",
        _ => "An error occurred"
    };

    public string Description => Code switch
    {
        StatusCodes.Status404NotFound => "The page or the record does not exist.",
        StatusCodes.Status413PayloadTooLarge => "Select fewer photos or smaller photos, then try again.",
        _ => "The server could not complete your request. Try again."
    };
}
