using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Domain.Entities
{
    public class Attachment
    {
        public int Id { get; set; }

        public int RequestId { get; set; }
        public Request Request { get; set; } = default!;

        public string OriginalFileName { get; set; } = default!;
        public string StoredFileName { get; set; } = default!;
        public string FilePath { get; set; } = default!;
        public string ContentType { get; set; } = default!;
        public long FileSizeBytes { get; set; }

        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
        public int UploadedByUserId { get; set; }
    }
}
