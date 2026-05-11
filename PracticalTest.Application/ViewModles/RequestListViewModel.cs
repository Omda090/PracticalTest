using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using PracticalTest.Domain.Entities;
using PracticalTest.Domain.Enums;

namespace PracticalTest.Application.ViewModels
{
    public class RequestListViewModel
    {
        public RequestStatus? Status { get; set; }

        public RequestPriority? Priority { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ToDate { get; set; }

        public List<Request> Requests { get; set; } = new();
    }

    public class AdminRequestListViewModel : RequestListViewModel
    {
        public List<AppUser> Employees { get; set; } = new();
    }
}