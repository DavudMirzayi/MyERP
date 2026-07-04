using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.Infrastructure.Shared.Files
{
    public sealed class FileStorageSettings
    {
        public const string SectionName = "FileStorage";

        public string Provider { get; init; } = "Local"; // Local | MinIO | S3
        public string BasePath { get; init; } = "uploads";
        public string BaseUrl { get; init; } = string.Empty;
        public long MaxFileSizeBytes { get; init; } = 10 * 1024 * 1024; // 10MB
        public string[] AllowedExtensions { get; init; } = [".jpg", ".jpeg", ".png", ".pdf", ".xlsx", ".docx"];

        // MinIO / S3
        public string Endpoint { get; init; } = string.Empty;
        public string AccessKey { get; init; } = string.Empty;
        public string SecretKey { get; init; } = string.Empty;
        public string BucketName { get; init; } = string.Empty;
        public bool UseSSL { get; init; } = true;
    }

}
