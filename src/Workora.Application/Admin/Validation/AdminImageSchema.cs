using Workora.Application.Admin.Errors;

namespace Workora.Application.Admin.Validation;

public static class AdminImageSchema
{
    public const int MaximumBytes = 5 * 1024 * 1024;

    internal static void ValidateReplacement(bool removeImage)
    {
        if (removeImage) throw AdminErrors.ConflictingImage();
    }

    internal static string Extension(string? contentType, byte[] content)
    {
        if (content.Length is < 12 or > MaximumBytes)
            throw AdminErrors.InvalidImage();

        ReadOnlySpan<byte> bytes = content;
        return contentType switch
        {
            "image/jpeg" when bytes.StartsWith(new byte[] { 0xff, 0xd8, 0xff }) => "jpg",
            "image/png" when bytes.StartsWith(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) => "png",
            "image/webp" when bytes.StartsWith("RIFF"u8) && bytes[8..12].SequenceEqual("WEBP"u8) => "webp",
            _ => throw AdminErrors.InvalidImageFormat()
        };
    }
}
