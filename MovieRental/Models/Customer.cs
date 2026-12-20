using System.ComponentModel.DataAnnotations;

namespace MovieRental.Models;

public class Customer
{
    public Guid Id { get; set; }

    [Required]
    public string Name { get; set; } = "";

    [Required, MaxLength(256)]
    public string Email { get; set; } = "";
}