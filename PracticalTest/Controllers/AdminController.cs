using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PracticalTest.Application.Abstractions.RequestService;
using PracticalTest.Application.ViewModels;
using PracticalTest.Application.ViewModles;
using PracticalTest.Domain.Enums;
using PracticalTest.Infrastructure.Helpers;
using PracticalTest.Infrastructure.Persistence;
using System;

namespace PracticalTest.Web.Controllers
{

    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IRequestService _requestService;

        public AdminController(ApplicationDbContext db, IRequestService requestService)
        {
            _db = db;
            _requestService = requestService;
        }
      

        [HttpGet]
        public async Task<IActionResult> Requests(AdminRequestListViewModel filter)
        {
            var query = _db.Requests
                .Include(x => x.CreatedByUser)
                .Include(x => x.AssignedToUser)
                .Include(x => x.Attachments)
                .AsQueryable();

            if (filter.Status.HasValue)
                query = query.Where(x => x.Status == filter.Status.Value);

            if (filter.Priority.HasValue)
                query = query.Where(x => x.Priority == filter.Priority.Value);

            if (filter.FromDate.HasValue)
                query = query.Where(x => x.CreatedDateUtc >= filter.FromDate.Value.Date);

            if (filter.ToDate.HasValue)
                query = query.Where(x => x.CreatedDateUtc < filter.ToDate.Value.Date.AddDays(1));

            filter.Requests = await query
                .OrderByDescending(x => x.CreatedDateUtc)
                .ToListAsync();

            filter.Employees = await _db.Users
                .Include(x => x.Role)
                .Where(x => x.IsActive && x.Role.Name == "Employee")
                .OrderBy(x => x.FullName)
                .ToListAsync();

            return View(filter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int requestId, RequestStatus status, int? assignedToUserId)
        {
            await _requestService.UpdateStatusAsync(
                requestId,
                "Admin",
                User.GetUserId(),
                (int)status,
                assignedToUserId);

            return RedirectToAction(nameof(Requests));
        }
    }
}
