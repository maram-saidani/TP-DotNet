using MovieRental.Models;

namespace MovieRental.Services;

public interface ICustomerService
{
    Task<Guid> EnsureCustomerAsync(ApplicationUser user);
}