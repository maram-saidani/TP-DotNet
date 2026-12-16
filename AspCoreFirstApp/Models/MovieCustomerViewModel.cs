// Models/MovieCustomerViewModel.cs
namespace AspCoreFirstApp.Models;

public class MovieCustomerViewModel
{
    public Movie Movie { get; set; } = null!;
    public List<Customer> Customers { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}