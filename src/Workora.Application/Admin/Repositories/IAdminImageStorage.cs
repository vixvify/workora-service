namespace Workora.Application.Admin.Repositories;

public interface IAdminImageStorage
{
    bool IsConfigured { get; }
    string? GetOwnedKey(string? url);
    Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken ct);
    Task DeleteAsync(string key, CancellationToken ct);
}
