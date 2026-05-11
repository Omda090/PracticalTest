using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Application.Abstractions.Files
{
    public interface IFileStorageService
    {
        Task<FileUploadResult> SaveAsync(IFormFile file, CancellationToken cancellationToken = default);
    }

    public sealed class FileUploadResult
    {
        public string OriginalFileName { get; init; } = default!;
        public string StoredFileName { get; init; } = default!;
        public string RelativePath { get; init; } = default!;
        public string ContentType { get; init; } = default!;
        public long FileSizeBytes { get; init; }
    }
}
