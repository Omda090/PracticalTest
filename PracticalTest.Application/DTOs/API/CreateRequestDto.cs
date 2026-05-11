using Microsoft.AspNetCore.Http;
using PracticalTest.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Application.DTOs.API
{
    public class CreateRequestDto
    {
        [Required, StringLength(100)]
        public string RequestType { get; set; } = default!;

        [Required, StringLength(100)]
        public string ServiceCategory { get; set; } = default!;

        [Required, StringLength(200)]
        public string Subject { get; set; } = default!;

        [Required, StringLength(2000)]
        public string Description { get; set; } = default!;

        [Required]
        public RequestPriority Priority { get; set; }

        public IFormFile? Attachment { get; set; }
    }

    public class UpdateRequestStatusDto
    {
        [Required]
        public RequestStatus Status { get; set; }

        public int? AssignedToUserId { get; set; }
    }
}
