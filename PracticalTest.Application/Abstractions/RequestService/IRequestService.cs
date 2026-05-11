using PracticalTest.Application.ViewModles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Application.Abstractions.RequestService
{
    public interface IRequestService
    {
        Task<int> CreateAsync(RequestCreateViewModel model, int createdByUserId, CancellationToken cancellationToken = default);
        Task UpdateStatusAsync(int requestId, string role, int currentUserId, int status, int? assignedToUserId, CancellationToken cancellationToken = default);
    }
}
