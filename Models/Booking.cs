namespace ExcOrganizator.Models;

public class Booking
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public int UserId { get; set; }

    public Trip Trip { get; set; }
}
