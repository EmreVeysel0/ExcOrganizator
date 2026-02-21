namespace ExcOrganizator.Models;

public class Trip
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Location { get; set; }
    public decimal Price { get; set; }
    public DateTime TripDate { get; set; }
}
