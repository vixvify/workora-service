using System.Diagnostics;
using Workora.Application.Admin.Errors;
using Workora.Application.Admin.Repositories;
using Workora.Application.Admin.Validation;

namespace Workora.Application.Admin.Services;

public sealed class AdminImageService(IAdminImageStorage storage)
{
    internal async Task<string> UploadAsync(byte[] bytes, string? contentType, CancellationToken ct)
    {
        var extension = AdminImageSchema.Extension(contentType, bytes);
        if (!storage.IsConfigured) throw AdminErrors.ImageUnavailable();

        var key = $"workora/images/{Guid.NewGuid():N}.{extension}";
        using var stream = new MemoryStream(bytes, writable: false);
        try
        {
            return await storage.UploadAsync(key, stream, contentType!, ct);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            await DeleteKeyAsync(key);
            throw AdminErrors.ImageUnavailable();
        }
    }

    internal Task DeleteOwnedAsync(string? url) =>
        storage.GetOwnedKey(url) is { } key ? DeleteKeyAsync(key) : Task.CompletedTask;

    private async Task DeleteKeyAsync(string key)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        try
        {
            await storage.DeleteAsync(key, timeout.Token);
        }
        catch (Exception error)
        {
            Trace.TraceWarning("Could not delete Workora image {0}: {1}", key, error.GetType().Name);
        }
    }
}
