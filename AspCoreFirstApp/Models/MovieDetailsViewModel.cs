using Microsoft.AspNetCore.Mvc.Rendering;

namespace AspCoreFirstApp.Models;

public class MovieDetailsViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Review> Reviews { get; set; } = new();
    public double AverageRating { get; set; }
    public SelectList Customers { get; set; } = null!;
}