namespace MyERP.BuildingBlocks.Application.Abstractions.Files
{
    public interface IFileStorageService
    {
        /// <summary>آپلود فایل و بازگشت path ذخیره‌شده</summary>
        Task<FileUploadResult> UploadAsync(FileUploadRequest request, CancellationToken cancellationToken = default);

        /// <summary>دریافت URL موقت برای دانلود</summary>
        Task<string> GetDownloadUrlAsync(string filePath, TimeSpan? expiry = null, CancellationToken cancellationToken = default);

        Task DeleteAsync(string filePath, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(string filePath, CancellationToken cancellationToken = default);

        Task<Stream> DownloadAsync(string filePath, CancellationToken cancellationToken = default);
    }

    public sealed record FileUploadRequest(Stream Content, string FileName, string ContentType, string? Folder = null, bool IsPublic = false);

    public sealed record FileUploadResult(string FilePath, string FileName, string ContentType, long SizeInBytes, string? PublicUrl = null);

}
