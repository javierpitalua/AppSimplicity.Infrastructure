using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Storage
{
    // Resultado standalone
    public record ArchivoUploadResult(
        string Url,
        string OriginalFileName,
        string BlobName,
        string ContentType,
        long Size,
        string StorageKey,
        string Container
    );

    public class AzureBlobArchivoStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;
        private readonly string _storageKey;

        private static string CleanFileName(string fileName)
        {
            return string.Concat(
                fileName
                    .Normalize(System.Text.NormalizationForm.FormD)
                    .Where(c => char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-')
            );
        }

        public AzureBlobArchivoStorageService(IConfiguration configuration)
        {
            var connectionString = configuration["Storage:ConnectionString"];
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("Storage:ConnectionString is not configured.");

            _blobServiceClient = new BlobServiceClient(connectionString);

            _containerName = configuration["Storage:ContainerName"]
                ?? throw new InvalidOperationException("Storage:ContainerName is not configured.");

            // Esto es solo un identificador lógico que guardas en BD
            _storageKey = _containerName;

        }

        public async Task<ArchivoUploadResult> UploadAsync(
            IFormFile file,
            string? folder,
            CancellationToken ct)
        {

            // 1) Container desde CONFIG (NO del request)
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync(
                PublicAccessType.None,
                cancellationToken: ct
            );

            // 2) Nombre del blob
            var originalFileName = Path.GetFileName(file.FileName);
            var safeFileName = CleanFileName(originalFileName);
            var blobName = $"{Guid.NewGuid():N}_{safeFileName}";

            if (!string.IsNullOrWhiteSpace(folder))
                blobName = $"{folder.Trim().Trim('/').ToLowerInvariant()}/{blobName}";

            // 3) Subida
            var blobClient = containerClient.GetBlobClient(blobName);

            var headers = new BlobHttpHeaders
            {
                ContentType = file.ContentType ?? "application/octet-stream"
            };

            await using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(
                stream,
                new BlobUploadOptions { HttpHeaders = headers },
                ct
            );

            // 4) Resultado
            return new ArchivoUploadResult(
                Url: blobClient.Uri.ToString(),
                OriginalFileName: originalFileName,
                BlobName: blobName,
                ContentType: headers.ContentType!,
                Size: file.Length,
                StorageKey: _storageKey,
                Container: _containerName
            );
        }

        public async Task<ArchivoUploadResult> UploadToContainerAsync(
            IFormFile file,
            string containerName,
            string? folder,
            CancellationToken ct)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob, cancellationToken: ct);

            var originalFileName = Path.GetFileName(file.FileName);
            var safeFileName = CleanFileName(originalFileName);
            var blobName = $"{Guid.NewGuid():N}_{safeFileName}";

            if (!string.IsNullOrWhiteSpace(folder))
                blobName = $"{folder.Trim().Trim('/').ToLowerInvariant()}/{blobName}";

            var blobClient = containerClient.GetBlobClient(blobName);

            var headers = new BlobHttpHeaders
            {
                ContentType = file.ContentType ?? "application/octet-stream"
            };

            await using var stream = file.OpenReadStream();
            await blobClient.UploadAsync(stream, new BlobUploadOptions { HttpHeaders = headers }, ct);

            return new ArchivoUploadResult(
                Url: blobClient.Uri.ToString(),
                OriginalFileName: originalFileName,
                BlobName: blobName,
                ContentType: headers.ContentType!,
                Size: file.Length,
                StorageKey: containerName,
                Container: containerName
            );
        }

        public async Task DeleteAsync(string blobName, string containerName, CancellationToken ct)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
            var blobClient = containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync(cancellationToken: ct);
        }

        public async Task<byte[]> DownloadAsByteArrayAsync(
            string blobName,
            CancellationToken ct)
        {
            var containerClient =
                _blobServiceClient.GetBlobContainerClient(_containerName);

            var blobClient = containerClient.GetBlobClient(blobName);

            if (!await blobClient.ExistsAsync(ct))
                throw new Exception("El archivo no existe en Blob Storage.");

            var response = await blobClient.DownloadContentAsync(ct);

            return response.Value.Content.ToArray();
        }
    }
}
