using System.ComponentModel.DataAnnotations;

namespace MovieRental.Models;

public class Movie
{
    public Guid Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = "";

    public Guid GenreId { get; set; }
    public Genre? Genre { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}