namespace MovieRental.Models;

public class Rental
{
    public int Id { get; set; }
    public Guid MovieId { get; set; }
    public Guid CustomerId { get; set; }
    public DateTime RentedAt { get; set; } = DateTime.UtcNow;
}