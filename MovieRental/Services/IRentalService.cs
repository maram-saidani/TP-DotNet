using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IRentalService
{
    Task<IReadOnlyList<RentalHistoryItem>> GetRentalHistoryAsync(Guid customerId);

    Task<IReadOnlyList<RentalHistoryItem>> GetLastRentalsAsync(Guid customerId, int n);

    Task<IReadOnlyList<MostRentedItem>> GetMostRentedMoviesAsync(int top);

    Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync();

    Task<double> GetAverageRentalsPerCustomerAsync();

    Task<RentResult> RentAsync(Guid customerId, Guid movieId);

    Task<RentalHistoryItem?> GetDetailsAsync(Guid customerId, int rentalId);
}