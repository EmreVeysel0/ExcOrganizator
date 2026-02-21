using ExcOrganizator.Data;
using ExcOrganizator.Models;
using Microsoft.AspNetCore.Mvc;

namespace ExcOrganizator.Controllers;

public class TripsController : Controller
{
    private readonly AppDbContext _context;
    private int currentUserId = 1;

    public TripsController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        return View(_context.Trips.ToList());
    }

    public IActionResult Details(int id)
    {
        var trip = _context.Trips.FirstOrDefault(t => t.Id == id);
        return View(trip);
    }

    public IActionResult Book(int id)
    {
        _context.Bookings.Add(new Booking { TripId = id, UserId = currentUserId });
        _context.SaveChanges();
        return RedirectToAction("MyTrips");
    }

    public IActionResult Cancel(int id)
    {
        var booking = _context.Bookings
            .FirstOrDefault(b => b.TripId == id && b.UserId == currentUserId);

        if (booking != null)
        {
            _context.Bookings.Remove(booking);
            _context.SaveChanges();
        }

        return RedirectToAction("MyTrips");
    }

    public IActionResult MyTrips()
    {
        var trips = _context.Bookings
            .Where(b => b.UserId == currentUserId)
            .Select(b => b.Trip)
            .ToList();

        return View(trips);
    }
}
