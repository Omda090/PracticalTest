using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PracticalTest.Application.Abstractions.Files;
using PracticalTest.Application.Abstractions.RequestService;
using PracticalTest.Application.ViewModles;
using PracticalTest.Domain.Entities;
using PracticalTest.Domain.Enums;
using PracticalTest.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticalTest.Infrastructure.Services
{
    public class RequestService : IRequestService
    {
        private readonly ApplicationDbContext _db;
        private readonly IFileStorageService _fileStorage;
        private readonly ILogger<RequestService> _logger;

        public RequestService(
            ApplicationDbContext db,
            IFileStorageService fileStorage,
            ILogger<RequestService> logger)
        {
            _db = db;
            _fileStorage = fileStorage;
            _logger = logger;
        }

        public async Task<int> CreateAsync(RequestCreateViewModel model, int createdByUserId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;

            await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                var request = new Request
                {
                    RequestType = model.RequestType,
                    ServiceCategory = model.ServiceCategory,
                    Subject = model.Subject,
                    Description = model.Description,
                    Priority = model.Priority,
                    Status = RequestStatus.New,
                    CreatedDateUtc = now,
                    CreatedByUserId = createdByUserId
                };

                _db.Requests.Add(request);
                await _db.SaveChangesAsync(cancellationToken);

                request.RequestNumber = $"REQ-{now:yyyyMMdd}-{request.Id:D6}";

                if (model.Attachment is not null)
                {
                    var file = await _fileStorage.SaveAsync(model.Attachment, cancellationToken);

                    _db.Attachments.Add(new Attachment
                    {
                        RequestId = request.Id,
                        OriginalFileName = file.OriginalFileName,
                        StoredFileName = file.StoredFileName,
                        FilePath = file.RelativePath,
                        ContentType = file.ContentType,
                        FileSizeBytes = file.FileSizeBytes,
                        UploadedAtUtc = now,
                        UploadedByUserId = createdByUserId
                    });
                }

                await _db.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                _logger.LogInformation("Request {RequestNumber} created by user {UserId}", request.RequestNumber, createdByUserId);

                return request.Id;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Failed to create request for user {UserId}", createdByUserId);
                throw;
            }
        }

        public async Task UpdateStatusAsync(int requestId, string role, int currentUserId, int status, int? assignedToUserId, CancellationToken cancellationToken = default)
        {
            var request = await _db.Requests.SingleOrDefaultAsync(x => x.Id == requestId, cancellationToken);

            if (request is null)
                throw new KeyNotFoundException("Request not found.");

            if (!string.Equals(role, "Admin", StringComparison.Ordinal))
                throw new UnauthorizedAccessException("Only Admin can change request status.");

            request.Status = (RequestStatus)status;
            request.AssignedToUserId = assignedToUserId;
            request.UpdatedDateUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Request {RequestId} updated by admin {UserId}. Status={Status}, AssignedTo={AssignedTo}",
                requestId, currentUserId, request.Status, assignedToUserId);
        }
    }
}
