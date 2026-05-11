using Azure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Domain.Entities
{
    public class AppUser
    {
        public int Id { get; set; }

        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string PasswordHash { get; set; } = default!;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

        public int RoleId { get; set; }
        public Role Role { get; set; } = default!;

        public ICollection<Request> CreatedRequests { get; set; } = new List<Request>();
        public ICollection<Request> AssignedRequests { get; set; } = new List<Request>();
    }
}
