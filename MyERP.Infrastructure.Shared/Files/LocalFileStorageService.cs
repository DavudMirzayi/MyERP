using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.BuildingBlocks.Application.Abstractions.Files;

namespace MyERP.Infrastructure.Shared.Files
{

    public sealed class LocalFileStorageService : IFileStorageService
    {
        private readonly FileStorageSettings _settings;
        private readonly ILogger<LocalFileStorageService> _logger;

        public LocalFileStorageService(IOptions<FileStorageSettings> settings, ILogger<LocalFileStorageService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<FileUploadResult> UploadAsync(FileUploadRequest request, CancellationToken cancellationToken = default)
        {
            ValidateFile(request);

            var folder = request.Folder ?? DateTimeOffset.UtcNow.ToString("yyyy/MM");
            var directory = Path.Combine(_settings.BasePath, folder);
            Directory.CreateDirectory(directory);

            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
            var uniqueFileName = $"{Guid.NewGuid():N}{extension}";
            var filePath = Path.Combine(folder, uniqueFileName).Replace("\\", "/");
            var fullPath = Path.Combine(_settings.BasePath, filePath);

            await using var fileStream = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await request.Content.CopyToAsync(fileStream, cancellationToken);

            var publicUrl = request.IsPublic && !string.IsNullOrEmpty(_settings.BaseUrl)
                ? $"{_settings.BaseUrl.TrimEnd('/')}/{filePath}"
                : null;

            _logger.LogInformation("File uploaded: {FilePath}", filePath);

            return new FileUploadResult(
                FilePath: filePath,
                FileName: request.FileName,
                ContentType: request.ContentType,
                SizeInBytes: request.Content.Length,
                PublicUrl: publicUrl
            );
        }

        public Task<string> GetDownloadUrlAsync(string filePath, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            var url = string.IsNullOrEmpty(_settings.BaseUrl)
                ? filePath
                : $"{_settings.BaseUrl.TrimEnd('/')}/{filePath}";
            return Task.FromResult(url);
        }

        public Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var fullPath = Path.Combine(_settings.BasePath, filePath);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                _logger.LogInformation("File deleted: {FilePath}", filePath);
            }
            return Task.CompletedTask;
        }

        public Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var fullPath = Path.Combine(_settings.BasePath, filePath);
            return Task.FromResult(File.Exists(fullPath));
        }

        public Task<Stream> DownloadAsync(string filePath, CancellationToken cancellationToken = default)
        {
            var fullPath = Path.Combine(_settings.BasePath, filePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException($"File not found: {filePath}");

            Stream stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return Task.FromResult(stream);
        }

        private void ValidateFile(FileUploadRequest request)
        {
            var extension = Path.GetExtension(request.FileName).ToLowerInvariant();

            if (!_settings.AllowedExtensions.Contains(extension))
                throw new InvalidOperationException($"File type");
        }
    }
}