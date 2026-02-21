using ExcOrganizator.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ExcOrganizator.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opt) : base(opt) { }

    public DbSet<Trip> Trips { get; set; }
    public DbSet<Booking> Bookings { get; set; }
}
