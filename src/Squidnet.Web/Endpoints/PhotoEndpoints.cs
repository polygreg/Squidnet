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
    /// so that a user who logged out cannot see the photo. If the browser has the photo already,
    /// the answer is 304 and the image data stays in the database.
    /// </summary>
    private static async Task<Results<FileContentHttpResult, StatusCodeHttpResult, NotFound>> GetPhotoAsync<TPhoto>(
        Guid id, ApplicationDbContext db, HttpContext context, CancellationToken cancellationToken)
        where TPhoto : PhotoBase
    {
        var photos = db.Set<TPhoto>().AsNoTracking().Where(p => p.Id == id);
        var entityTag = new EntityTagHeaderValue($"\"{id:N}\"");
        var requestTags = context.Request.GetTypedHeaders().IfNoneMatch;

        if (requestTags.Any(tag => tag.Compare(entityTag, useStrongComparison: false))
            && await photos.AnyAsync(cancellationToken))
        {
            SetCacheHeaders();
            context.Response.GetTypedHeaders().ETag = entityTag;
            return TypedResults.StatusCode(StatusCodes.Status304NotModified);
        }

        var photo = await photos.SingleOrDefaultAsync(cancellationToken);
        if (photo is null)
        {
            return TypedResults.NotFound();
        }

        SetCacheHeaders();
        return TypedResults.File(photo.Content, photo.ContentType, entityTag: entityTag);

        void SetCacheHeaders() => context.Response.Headers.CacheControl = "private, no-cache";
    }
}
