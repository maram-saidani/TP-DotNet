using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class RentalService : IRentalService
{
    private readonly IGenericRepository<Rental> _rentals;
    private readonly IMovieRepository _movies;

    private readonly IUnitOfWork<RentalDbContext> _rentalUow;
    private readonly IUnitOfWork<CatalogDbContext> _catalogUow;

    public RentalService(
        IGenericRepository<Rental> rentals,
        IMovieRepository movies,
        IUnitOfWork<RentalDbContext> rentalUow,
        IUnitOfWork<CatalogDbContext> catalogUow)
    {
        _rentals = rentals;
        _movies = movies;
        _rentalUow = rentalUow;
        _catalogUow = catalogUow;
    }

    private async Task<List<RentalHistoryItem>> ToHistoryAsync(
        List<Rental> rentals)
    {
        var ids = rentals.Select(r => r.MovieId).Distinct().ToList();

        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return rentals.Select(r => new RentalHistoryItem(
            r.Id,
            titles.GetValueOrDefault(r.MovieId, "(supprimé)"),
            r.RentedAt
        )).ToList();
    }

    public async Task<IReadOnlyList<RentalHistoryItem>>
        GetRentalHistoryAsync(Guid customerId)
    {
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .ToListAsync();

        return await ToHistoryAsync(rentals);
    }

    public async Task<IReadOnlyList<RentalHistoryItem>>
        GetLastRentalsAsync(Guid customerId, int n)
    {
        var rentals = await _rentals.Query()
            .Where(r => r.CustomerId == customerId)
            .OrderByDescending(r => r.RentedAt)
            .Take(Math.Max(0, n))
            .ToListAsync();

        return await ToHistoryAsync(rentals);
    }

    public async Task<IReadOnlyList<MostRentedItem>>
        GetMostRentedMoviesAsync(int top)
    {
        var groups = await _rentals.Query()
            .GroupBy(r => r.MovieId)
            .Select(g => new
            {
                MovieId = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(g => g.Count)
            .Take(Math.Max(0, top))
            .ToListAsync();

        var ids = groups.Select(g => g.MovieId).ToList();

        var titles = await _movies.Query()
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id, m => m.Name);

        return groups.Select(g => new MostRentedItem(
            titles.GetValueOrDefault(g.MovieId, "(supprimé)"),
            g.Count
        )).ToList();
    }

    public async Task<IReadOnlyList<Movie>> GetNeverRentedMoviesAsync()
    {
        var rentedIds = await _rentals.Query()
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        return await _movies.Query()
            .AsNoTracking()
            .Where(m => !rentedIds.Contains(m.Id))
            .ToListAsync();
    }

    public async Task<double> GetAverageRentalsPerCustomerAsync()
    {
        var counts = _rentals.Query()
            .GroupBy(r => r.CustomerId)
            .Select(g => g.Count());

        return await counts.AnyAsync()
            ? await counts.AverageAsync(c => (double)c)
            : 0;
    }

    public async Task<RentResult> RentAsync(
        Guid customerId, Guid movieId)
    {
        var movie = await _movies.GetByIdAsync(movieId);

        if (movie is null)
            return new(false, "Film introuvable.");

        if (!movie.IsAvailable)
            return new(false, "Ce film est déjà loué.");

        movie.IsAvailable = false;

        try
        {
            // Vérification de la concurrence grâce à RowVersion.
            await _catalogUow.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return new(false,
                "Ce film vient d'être loué par un autre client.");
        }

        try
        {
            await _rentals.AddAsync(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId
            });

            await _rentalUow.SaveChangesAsync();
        }
        catch
        {
            // Compensation si l'enregistrement de la location échoue.
            movie.IsAvailable = true;
            await _catalogUow.SaveChangesAsync();

            throw;
        }

        return new(true, "Location enregistrée.");
    }

    public async Task<RentalHistoryItem?> GetDetailsAsync(
        Guid customerId, int rentalId)
    {

        var rental = await _rentals.Query()
            .FirstOrDefaultAsync(r =>
               r.Id == rentalId &&
                r.CustomerId == customerId);

        if (rental is null)
            return null;

        var history = await ToHistoryAsync(new List<Rental> { rental });

        return history.FirstOrDefault();
    }
}