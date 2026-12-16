using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public class RentalService
{
    private readonly ApplicationDbContext _catalog;
    private readonly RentalDbContext _rental;

    public RentalService(ApplicationDbContext catalog, RentalDbContext rental)
    {
        _catalog = catalog;
        _rental = rental;
    }

    public async Task<(bool Success, string? Error)> RentAsync(int movieId, int customerId)
    {
        var movie = await _catalog.Movies.FirstOrDefaultAsync(m => m.Id == movieId);
        if (movie == null) return (false, "Film introuvable.");
        if (!movie.IsAvailable) return (false, "Ce film n'est pas disponible.");

        if (!await _rental.Customers.AnyAsync(c => c.Id == customerId))
            return (false, "Client introuvable.");

        // Étape 1 : base catalogue (concurrence optimiste via RowVersion)
        movie.IsAvailable = false;
        try
        {
            await _catalog.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Ce film vient d'être loué par un autre utilisateur.");
        }

        // Étape 2 : base location, avec compensation si échec
        try
        {
            _rental.Rentals.Add(new Rental
            {
                MovieId = movieId,
                CustomerId = customerId,
                RentedAt = DateTime.UtcNow
            });
            await _rental.SaveChangesAsync();
        }
        catch (Exception)
        {
            movie.IsAvailable = true;               // compensation
            await _catalog.SaveChangesAsync();
            return (false, "La location a échoué, le film a été remis en disponibilité.");
        }

        return (true, null);
    }
}