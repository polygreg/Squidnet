using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Squidnet.Web.Infrastructure;

/// <summary>Shared functions for Razor Pages.</summary>
public static class PageModelExtensions
{
    /// <summary>The TempData key that the layout reads to show a message.</summary>
    public const string StatusMessageKey = "StatusMessage";

    /// <summary>Sets a message that the layout shows on the next page.</summary>
    public static void SetStatusMessage(this PageModel page, string message) =>
        page.TempData[StatusMessageKey] = message;

    /// <summary>Copies the errors of an Identity operation to the model state.</summary>
    public static void AddIdentityErrors(this ModelStateDictionary modelState, IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            modelState.AddModelError(string.Empty, error.Description);
        }
    }
}
