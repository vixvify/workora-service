using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Workora.Application.Admin.Errors;
using Workora.Application.Admin.Validation;

namespace Workora.Web.Schemas.Admin;

public sealed class AdminFormRequest
{
    public const int RequestLimit = AdminImageSchema.MaximumBytes + 32 * 1024;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        Converters = { new JsonStringEnumConverter(allowIntegerValues: false) }
    };

    [Required, StringLength(24 * 1024)]
    public string Data { get; init; } = "";
    public IFormFile? Image { get; init; }

    public T Parse<T>() where T : class
    {
        try
        {
            return JsonSerializer.Deserialize<T>(Data, Json) ?? throw AdminErrors.InvalidInput("Supply a record to save.");
        }
        catch (JsonException)
        {
            throw AdminErrors.InvalidInput("Some record fields have an invalid format.");
        }
    }

    public async Task<byte[]?> ReadImageAsync(CancellationToken ct)
    {
        if (Image is null) return null;
        if (Image.Length is <= 0 or > AdminImageSchema.MaximumBytes)
            throw AdminErrors.InvalidInput("Use an image up to 5 MB.");

        using var stream = new MemoryStream((int)Image.Length);
        await Image.CopyToAsync(stream, ct);
        return stream.ToArray();
    }
}
