using System.ComponentModel.DataAnnotations;
using System.Globalization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Squidnet.Web.Infrastructure;

/// <summary>
/// Limits the number and the size of uploaded photos, on the server and in the browser.
/// One form can upload 5 photos of 5 MB. This is less than the request limit of 30 MB in Kestrel and IIS.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class PhotoUploadAttribute(int maxFiles = 1) : ValidationAttribute, IClientModelValidator
{
    public const int MaxFileMegabytes = 5;
    private const int MaxFileBytes = MaxFileMegabytes * 1024 * 1024;

    public int MaxFiles { get; } = maxFiles;

    /// <inheritdoc />
    public override string FormatErrorMessage(string name) => MaxFiles == 1
        ? $"The photo must not be larger than {MaxFileMegabytes} MB."
        : $"Select a maximum of {MaxFiles} photos. Each photo must not be larger than {MaxFileMegabytes} MB.";

    /// <inheritdoc />
    public override bool IsValid(object? value) => value switch
    {
        IFormFile file => file.Length <= MaxFileBytes,
        IReadOnlyCollection<IFormFile> files => files.Count <= MaxFiles && files.All(f => f.Length <= MaxFileBytes),
        _ => true
    };

    /// <summary>Adds the attributes that the "photoupload" rule in site.js uses.</summary>
    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-photoupload", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
        context.Attributes.TryAdd("data-val-photoupload-maxfiles", MaxFiles.ToString(CultureInfo.InvariantCulture));
        context.Attributes.TryAdd("data-val-photoupload-maxbytes", MaxFileBytes.ToString(CultureInfo.InvariantCulture));
    }
}
