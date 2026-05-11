using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticalTest.Application.Abstractions.RequestService;
using PracticalTest.Application.DTOs.API;
using PracticalTest.Application.ViewModles;
using PracticalTest.Domain.Enums;
using PracticalTest.Infrastructure.Helpers;
using PracticalTest.Infrastructure.Persistence;
using System;

namespace PracticalTest.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IRequestService _requestService;

        public RequestsApiController(ApplicationDbContext db, IRequestService requestService)
        {
            _db = db;
            _requestService = requestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] RequestStatus? status,
            [FromQuery] RequestPriority? priority,
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate)
        {
            var isAdmin = User.IsInRole("Admin");
            var userId = User.GetUserId();

            var query = _db.Requests
                .Include(x => x.CreatedByUser)
                .Include(x => x.AssignedToUser)
                .AsQueryable();

            if (!isAdmin)
                query = query.Where(x => x.CreatedByUserId == userId);

            if (status.HasValue)
                query = query.Where(x => x.Status == status);

            if (priority.HasValue)
                query = query.Where(x => x.Priority == priority);

            if (fromDate.HasValue)
                query = query.Where(x => x.CreatedDateUtc >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(x => x.CreatedDateUtc < toDate.Value.Date.AddDays(1));

            var result = await query
                .OrderByDescending(x => x.CreatedDateUtc)
                .Select(x => new
                {
                    x.Id,
                    x.RequestNumber,
                    x.RequestType,
                    x.ServiceCategory,
                    x.Subject,
                    x.Priority,
                    x.Status,
                    x.CreatedDateUtc,
                    CreatedBy = x.CreatedByUser.FullName,
                    AssignedTo = x.AssignedToUser != null ? x.AssignedToUser.FullName : null
                })
                .ToListAsync();

            return Ok(result);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateRequestDto dto)
        {
            var vm = new RequestCreateViewModel
            {
                RequestType = dto.RequestType,
                ServiceCategory = dto.ServiceCategory,
                Subject = dto.Subject,
                Description = dto.Description,
                Priority = dto.Priority,
                Attachment = dto.Attachment
            };

            var id = await _requestService.CreateAsync(vm, User.GetUserId());

            return CreatedAtAction(nameof(GetAll), new { id }, new
            {
                Message = "Request created successfully",
                RequestId = id
            });
        }

        [HttpPut("{id:int}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateRequestStatusDto dto)
        {
            await _requestService.UpdateStatusAsync(
                id,
                "Admin",
                User.GetUserId(),
                (int)dto.Status,
                dto.AssignedToUserId);

            return Ok(new { Message = "Status updated successfully" });
        }
    }
}
