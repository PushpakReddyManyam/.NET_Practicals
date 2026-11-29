using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusServiceDesk.Data;
using CampusServiceDesk.Models;

namespace CampusServiceDesk.Controllers;

[Route("api/service-requests")]
[ApiController]
public class ServiceRequestsApiController : ControllerBase
{
    private readonly CampusDbContext _context;

    public ServiceRequestsApiController(CampusDbContext context)
    {
        _context = context;
    }

    // GET: api/service-requests
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ServiceRequest>>> GetRequests()
    {
        return await _context.ServiceRequests
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();
    }

    // GET: api/service-requests/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceRequest>> GetRequest(int id)
    {
        var request = await _context.ServiceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        return request;
    }

    // POST: api/service-requests
    [HttpPost]
    public async Task<ActionResult<ServiceRequest>> CreateRequest(ServiceRequestInput input)
    {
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

        return CreatedAtAction(nameof(GetRequest), new { id = request.Id }, request);
    }

    // PUT: api/service-requests/5/status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var request = await _context.ServiceRequests.FindAsync(id);

        if (request == null)
            return NotFound();

        if (status != "Pending" && status != "In Progress" && status != "Completed")
            return BadRequest("Invalid status.");

        request.Status = status;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}