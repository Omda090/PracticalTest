using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using PracticalTest.Application.Abstractions.Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".png", ".jpg", ".jpeg", ".doc", ".docx"
    };

        private const long MaxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<FileUploadResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            if (file is null || file.Length == 0)
                throw new InvalidOperationException("Attachment is empty.");

            if (file.Length > MaxFileSize)
                throw new InvalidOperationException("Attachment exceeds the allowed size.");

            var extension = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
                throw new InvalidOperationException("Attachment type is not allowed.");

            var originalFileName = Path.GetFileName(file.FileName);
            var storedFileName = $"{Guid.NewGuid():N}{extension}";
            var relativeFolder = Path.Combine("uploads", "requests");
            var absoluteFolder = Path.Combine(_environment.WebRootPath, relativeFolder);

            Directory.CreateDirectory(absoluteFolder);

            var absolutePath = Path.Combine(absoluteFolder, storedFileName);

            await using (var stream = new FileStream(absolutePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            return new FileUploadResult
            {
                OriginalFileName = originalFileName,
                StoredFileName = storedFileName,
                RelativePath = Path.Combine(relativeFolder, storedFileName).Replace("\\", "/"),
                ContentType = file.ContentType ?? "application/octet-stream",
                FileSizeBytes = file.Length
            };
        }
    }
}
