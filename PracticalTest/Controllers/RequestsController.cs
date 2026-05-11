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
    [Authorize]
    public class RequestsController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly IRequestService _requestService;
        private readonly ILogger<RequestsController> _logger;

        public RequestsController(
            ApplicationDbContext db,
            IRequestService requestService,
            ILogger<RequestsController> logger)
        {
            _db = db;
            _requestService = requestService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(RequestListViewModel filter)
        {
            var userId = User.GetUserId();
            var isAdmin = User.IsInRole("Admin");

            var query = _db.Requests
                .Include(x => x.CreatedByUser)
                .Include(x => x.AssignedToUser)
                .Include(x => x.Attachments)
                .AsQueryable();

            if (!isAdmin)
            {
                query = query.Where(x => x.CreatedByUserId == userId);
            }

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

            return View(filter);
        }

        [HttpGet]
        public IActionResult Create() => View(new RequestCreateViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RequestCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var id = await _requestService.CreateAsync(model, User.GetUserId());
                TempData["Success"] = "Request created successfully.";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create request");
                ModelState.AddModelError(string.Empty, "Something went wrong while creating the request.");
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.GetUserId();
            var isAdmin = User.IsInRole("Admin");

            var request = await _db.Requests
                .Include(x => x.CreatedByUser)
                .Include(x => x.AssignedToUser)
                .Include(x => x.Attachments)
                .SingleOrDefaultAsync(x => x.Id == id);

            if (request is null)
                return NotFound();

            if (!isAdmin && request.CreatedByUserId != userId)
                return Forbid();

            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.GetUserId();
            var isAdmin = User.IsInRole("Admin");

            var request = await _db.Requests.SingleOrDefaultAsync(x => x.Id == id);

            if (request is null)
                return NotFound();

            if (!isAdmin && request.CreatedByUserId != userId)
                return Forbid();

            if (request.Status == RequestStatus.Closed || request.Status == RequestStatus.Resolved)
                return BadRequest("Closed or resolved requests can't be edited.");

            var vm = new RequestCreateViewModel
            {
                RequestType = request.RequestType,
                ServiceCategory = request.ServiceCategory,
                Subject = request.Subject,
                Description = request.Description,
                Priority = request.Priority
            };

            ViewBag.RequestId = request.Id;
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, RequestCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.RequestId = id;
                return View(model);
            }

            var userId = User.GetUserId();
            var isAdmin = User.IsInRole("Admin");

            var request = await _db.Requests.SingleOrDefaultAsync(x => x.Id == id);
            if (request is null)
                return NotFound();

            if (!isAdmin && request.CreatedByUserId != userId)
                return Forbid();

            if (request.Status == RequestStatus.Closed || request.Status == RequestStatus.Resolved)
                return BadRequest("Closed or resolved requests can't be edited.");

            request.RequestType = model.RequestType;
            request.ServiceCategory = model.ServiceCategory;
            request.Subject = model.Subject;
            request.Description = model.Description;
            request.Priority = model.Priority;
            request.UpdatedDateUtc = DateTime.UtcNow;

            await _db.SaveChangesAsync();

            TempData["Success"] = "Request updated successfully.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
