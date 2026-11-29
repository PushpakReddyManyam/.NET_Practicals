using Microsoft.EntityFrameworkCore;
using CampusServiceDesk.Models;

namespace CampusServiceDesk.Data;

public class CampusDbContext : DbContext
{
    public CampusDbContext(DbContextOptions<CampusDbContext> options)
        : base(options)
    {
    }

    public DbSet<ServiceRequest> ServiceRequests { get; set; }
}