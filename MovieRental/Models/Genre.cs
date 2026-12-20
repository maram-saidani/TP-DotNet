using System.ComponentModel.DataAnnotations;

namespace MovieRental.Models;

public class Genre
{
    public Guid Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = "";

    public ICollection<Movie> Movies { get; set; } = new List<Movie>();
}