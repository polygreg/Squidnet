using SkiaSharp;

namespace Squidnet.Web.Services;

/// <summary>Makes uploaded photos safe and small before they go into the database.</summary>
public class PhotoProcessor
{
    public const string OutputContentType = "image/jpeg";

    private const int MaxOutputEdge = 1600;
    private const long MaxInputPixels = 50_000_000;
    private const int JpegQuality = 85;

    /// <summary>
    /// Decodes a JPEG, PNG or WebP image, corrects its orientation, decreases its size and encodes it as a new JPEG.
    /// The new image does not contain the metadata of the initial file, for example the GPS location.
    /// </summary>
    /// <returns>The JPEG data, or <see langword="null"/> if the file is not a permitted image.</returns>
    public byte[]? Process(Stream input)
    {
        using var data = SKData.Create(input);
        using var codec = data is null ? null : SKCodec.Create(data);

        if (codec is null
            || codec.EncodedFormat is not (SKEncodedImageFormat.Jpeg or SKEncodedImageFormat.Png or SKEncodedImageFormat.Webp)
            || (long)codec.Info.Width * codec.Info.Height > MaxInputPixels)
        {
            return null;
        }

        using var source = SKBitmap.Decode(codec);
        if (source is null)
        {
            return null;
        }

        var scale = Math.Min(1f, (float)MaxOutputEdge / Math.Max(source.Width, source.Height));
        var width = Math.Max(1, (int)(source.Width * scale));
        var height = Math.Max(1, (int)(source.Height * scale));

        // Orientations 5 to 8 turn the image through 90 degrees, thus the width and the height change places.
        var isTurned = codec.EncodedOrigin >= SKEncodedOrigin.LeftTop;

        using var surface = SKSurface.Create(new SKImageInfo(isTurned ? height : width, isTurned ? width : height));
        using var image = SKImage.FromBitmap(source);

        // JPEG does not have transparency, thus the background is white.
        surface.Canvas.Clear(SKColors.White);
        surface.Canvas.Concat(GetOrientationMatrix(codec.EncodedOrigin, width, height));
        surface.Canvas.DrawImage(
            image,
            new SKRect(0, 0, width, height),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

        using var snapshot = surface.Snapshot();
        using var output = snapshot.Encode(SKEncodedImageFormat.Jpeg, JpegQuality);
        return output.ToArray();
    }

    /// <summary>Gets the matrix that turns an image with the given EXIF orientation the correct way up.</summary>
    private static SKMatrix GetOrientationMatrix(SKEncodedOrigin origin, float width, float height) => origin switch
    {
        // Values: scaleX, skewX, transX, skewY, scaleY, transY, then the perspective row.
        SKEncodedOrigin.TopRight => new SKMatrix(-1, 0, width, 0, 1, 0, 0, 0, 1),
        SKEncodedOrigin.BottomRight => new SKMatrix(-1, 0, width, 0, -1, height, 0, 0, 1),
        SKEncodedOrigin.BottomLeft => new SKMatrix(1, 0, 0, 0, -1, height, 0, 0, 1),
        SKEncodedOrigin.LeftTop => new SKMatrix(0, 1, 0, 1, 0, 0, 0, 0, 1),
        SKEncodedOrigin.RightTop => new SKMatrix(0, -1, height, 1, 0, 0, 0, 0, 1),
        SKEncodedOrigin.RightBottom => new SKMatrix(0, -1, height, -1, 0, width, 0, 0, 1),
        SKEncodedOrigin.LeftBottom => new SKMatrix(0, 1, 0, -1, 0, width, 0, 0, 1),
        _ => SKMatrix.Identity
    };
}
