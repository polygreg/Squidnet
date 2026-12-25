using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
using Squidnet.Web.Data;
using Squidnet.Web.Models;

namespace Squidnet.Web.Endpoints;

/// <summary>Endpoints that send photos from the database to users who are logged in.</summary>
public static class PhotoEndpoints
{
    /// <summary>Adds the photo endpoints. The fallback authorization policy protects them.</summary>
    public static void MapPhotoEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/photos/profile/{id:guid}", GetPhotoAsync<ProfilePhoto>).WithName("ProfilePhoto");
        app.MapGet("/photos/additional/{id:guid}", GetPhotoAsync<AdditionalPhoto>).WithName("AdditionalPhoto");
    }

    /// <summary>
    /// Gets one photo from its table. The browser must ask the server each time (no-cache),
    /// so that a user who logged out cannot see the photo. The ETag prevents a second download.
    /// </summary>
    private static async Task<Results<FileContentHttpResult, NotFound>> GetPhotoAsync<TPhoto>(
        Guid id, ApplicationDbContext db, HttpContext context, CancellationToken cancellationToken)
        where TPhoto : PhotoBase
    {
        var photo = await db.Set<TPhoto>().AsNoTracking().SingleOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (photo is null)
        {
            return TypedResults.NotFound();
        }

        context.Response.Headers.CacheControl = "private, no-cache";
        return TypedResults.File(photo.Content, photo.ContentType, entityTag: new EntityTagHeaderValue($"\"{photo.Id:N}\""));
    }
}
