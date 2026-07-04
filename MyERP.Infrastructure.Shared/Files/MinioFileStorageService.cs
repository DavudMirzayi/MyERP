using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MyERP.BuildingBlocks.Application.Abstractions.Files;

namespace MyERP.Infrastructure.Shared.Files
{

    public sealed class MinioFileStorageService : IFileStorageService
    {
        // private readonly IMinioClient _minio;
        private readonly FileStorageSettings _settings;
        private readonly ILogger<MinioFileStorageService> _logger;

        public MinioFileStorageService(IOptions<FileStorageSettings> settings, ILogger<MinioFileStorageService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
            //_minio = new MinioClient()
            //    .WithEndpoint(_settings.Endpoint)
            //    .WithCredentials(_settings.AccessKey, _settings.SecretKey)
            //    .WithSSL(_settings.UseSSL)
            //    .Build();
        }

        public Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Stream> DownloadAsync(string filePath, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetDownloadUrlAsync(string filePath, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<FileUploadResult> UploadAsync(FileUploadRequest request, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        //public async Task<FileUploadResult> UploadAsync(FileUploadRequest request, CancellationToken cancellationToken = default)
        //{
        //    await EnsureBucketExistsAsync(cancellationToken);

        //    var folder = request.Folder ?? DateTimeOffset.UtcNow.ToString("yyyy/MM");
        //    var extension = Path.GetExtension(request.FileName).ToLowerInvariant();
        //    var objectName = $"{folder}/{Guid.NewGuid():N}{extension}";

        //    //var putArgs = new PutObjectArgs().WithBucket(_settings.BucketName)
        //    //    .WithObject(objectName)
        //    //    .WithStreamData(request.Content)
        //    //    .WithObjectSize(request.Content.Length)
        //    //    .WithContentType(request.ContentType);

        //   // await _minio.PutObjectAsync(putArgs, cancellationToken);

        //    var publicUrl = request.IsPublic
        //        ? $"{((_settings.UseSSL) ? "https" : "http")}://{_settings.Endpoint}/{_settings.BucketName}/{objectName}"
        //        : null;

        //    _logger.LogInformation("File uploaded to MinIO: {ObjectName}", objectName);

        //    return new FileUploadResult(
        //        FilePath: objectName,
        //        FileName: request.FileName,
        //        ContentType: request.ContentType,
        //        SizeInBytes: request.Content.Length,
        //        PublicUrl: publicUrl
        //    );
        //}

        //public async Task<string> GetDownloadUrlAsync(string filePath, TimeSpan? expiry = null, CancellationToken cancellationToken = default)
        //{
        //    var args = new PresignedGetObjectArgs()
        //        .WithBucket(_settings.BucketName)
        //        .WithObject(filePath)
        //        .WithExpiry((int)(expiry ?? TimeSpan.FromHours(1)).TotalSeconds);

        //    return await _minio.PresignedGetObjectAsync(args);

        //}

        //public async Task DeleteAsync(string filePath, CancellationToken cancellationToken = default)
        //{
        //    var args = new RemoveObjectArgs()
        //        .WithBucket(_settings.BucketName)
        //        .WithObject(filePath);

        //    await _minio.RemoveObjectAsync(args, cancellationToken);
        //}

        //public async Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        var args = new StatObjectArgs()
        //            .WithBucket(_settings.BucketName)
        //            .WithObject(filePath);
        //        await _minio.StatObjectAsync(args, cancellationToken);
        //        return true;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        //public async Task<Stream> DownloadAsync(string filePath, CancellationToken cancellationToken = default)
        //{
        //    var memoryStream = new MemoryStream();
        //    var args = new GetObjectArgs()
        //        .WithBucket(_settings.BucketName)
        //        .WithObject(filePath)
        //        .WithCallbackStream(stream => stream.CopyTo(memoryStream));

        //    await _minio.GetObjectAsync(args, cancellationToken);
        //    memoryStream.Position = 0;
        //    return memoryStream;
        //}

        //private async Task EnsureBucketExistsAsync(CancellationToken cancellationToken)
        //{
        //    var exists = await _minio.BucketExistsAsync(
        //        new BucketExistsArgs().WithBucket(_settings.BucketName), cancellationToken);

        //    if (!exists)
        //        await _minio.MakeBucketAsync(
        //            new MakeBucketArgs().WithBucket(_settings.BucketName), cancellationToken);
        //}
    }

}
