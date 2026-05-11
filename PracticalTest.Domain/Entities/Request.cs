using PracticalTest.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Domain.Entities
{
    public class Request
    {
        public int Id { get; set; }

        // Nullable initially so we can save, get Id, then generate it safely
        public string? RequestNumber { get; set; }

        public string RequestType { get; set; } = default!;
        public string ServiceCategory { get; set; } = default!;
        public string Subject { get; set; } = default!;
        public string Description { get; set; } = default!;

        public RequestPriority Priority { get; set; }
        public RequestStatus Status { get; set; } = RequestStatus.New;

        public DateTime CreatedDateUtc { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDateUtc { get; set; }

        public int CreatedByUserId { get; set; }
        public AppUser CreatedByUser { get; set; } = default!;

        public int? AssignedToUserId { get; set; }
        public AppUser? AssignedToUser { get; set; }

        public ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
    }
}
