using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusServiceDesk.Data;
using CampusServiceDesk.Models;

namespace CampusServiceDesk.Controllers;

public class ServiceRequestsController : Controller
{
    private readonly CampusDbContext _context;

    public ServiceRequestsController(CampusDbContext context)
    {
        _context = context;
    }

    // Display all service requests and search
    public async Task<IActionResult> Index(string? search)
    {
        var requests = _context.ServiceRequests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            requests = requests.Where(r =>
                r.StudentName.Contains(search) ||
                r.EnrollmentNo.Contains(search) ||
                r.Category.Contains(search));
        }

        ViewBag.Search = search;

        return View(await requests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync());
    }

    // Display create form
    public IActionResult Create()
    {
        return View();
    }

    // Submit create form
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ServiceRequestInput input)
    {
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        var request = new ServiceRequest
        {
            StudentName = input.StudentName,
            EnrollmentNo = input.EnrollmentNo,
            Category = input.Category,
            Description = input.Description,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _context.ServiceRequests.Add(request);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Update request status
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status)
    {
        var request = await _context.ServiceRequests.FindAsync(id);

        if (request == null)
        {
            return NotFound();
        }

        if (status != "Pending" && status != "In Progress" && status != "Completed")
        {
            return BadRequest("Invalid status.");
        }

        request.Status = status;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}