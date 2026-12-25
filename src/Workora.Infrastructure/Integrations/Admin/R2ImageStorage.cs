using System.Text.RegularExpressions;
using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Workora.Application.Admin.Repositories;

namespace Workora.Infrastructure.Integrations.Admin;

internal sealed partial class R2ImageStorage : IAdminImageStorage, IDisposable
{
    private readonly IAmazonS3? _client;
    private readonly string? _bucket;
    private readonly Uri? _publicBase;
    private readonly bool _useTls;

    public R2ImageStorage(IConfiguration configuration)
    {
        var accountId = configuration["R2:AccountId"];
        var endpoint = configuration["R2:Endpoint"] ?? (string.IsNullOrWhiteSpace(accountId)
            ? null : $"https://{accountId}.r2.cloudflarestorage.com");
        var accessKey = configuration["R2:AccessKeyId"];
        var secretKey = configuration["R2:SecretAccessKey"];
        _bucket = configuration["R2:BucketName"];

        if (string.IsNullOrWhiteSpace(accessKey) || string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(_bucket)
            || !Uri.TryCreate(endpoint, UriKind.Absolute, out var service)
            || !(service.Scheme == Uri.UriSchemeHttps || (service.IsLoopback && service.Scheme == Uri.UriSchemeHttp))
            || !Uri.TryCreate(configuration["R2:PublicUrl"], UriKind.Absolute, out var publicUrl)
            || publicUrl.Scheme != Uri.UriSchemeHttps || publicUrl.UserInfo.Length != 0
            || publicUrl.Query.Length != 0 || publicUrl.Fragment.Length != 0)
            return;

        _publicBase = new Uri(publicUrl.AbsoluteUri.TrimEnd('/') + "/");
        _useTls = service.Scheme == Uri.UriSchemeHttps;
        _client = new AmazonS3Client(accessKey, secretKey, new AmazonS3Config
        {
            ServiceURL = service.AbsoluteUri.TrimEnd('/'),
            AuthenticationRegion = "auto",
            ForcePathStyle = true,
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
            MaxErrorRetry = 1,
            Timeout = TimeSpan.FromSeconds(12)
        });
    }

    public bool IsConfigured => _client is not null;

    public async Task<string> UploadAsync(string key, Stream content, string contentType, CancellationToken ct)
    {
        await _client!.PutObjectAsync(new PutObjectRequest
        {
            BucketName = _bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            DisablePayloadSigning = _useTls,
            UseChunkEncoding = false
        }, ct);
        return new Uri(_publicBase!, key).AbsoluteUri;
    }

    public Task DeleteAsync(string key, CancellationToken ct) =>
        _client!.DeleteObjectAsync(new DeleteObjectRequest { BucketName = _bucket, Key = key }, ct);

    public string? GetOwnedKey(string? url)
    {
        if (_publicBase is null || !Uri.TryCreate(url, UriKind.Absolute, out var image)
            || image.Query.Length != 0 || image.Fragment.Length != 0 || !_publicBase.IsBaseOf(image)) return null;

        var key = _publicBase.MakeRelativeUri(image).ToString();
        return OwnedKey().IsMatch(key) ? key : null;
    }

    [GeneratedRegex(@"\Aworkora/images/[0-9a-f]{32}\.(jpg|png|webp)\z", RegexOptions.CultureInvariant)]
    private static partial Regex OwnedKey();

    public void Dispose() => _client?.Dispose();
}
