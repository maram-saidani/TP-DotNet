using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;

namespace MovieRental.Repositories;

public class MovieRepository
    : GenericRepository<CatalogDbContext, Movie>,
      IMovieRepository
{
    public MovieRepository(CatalogDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Movie>> GetByGenreAsync(Guid genreId)
    {
        return await Set.AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.GenreId == genreId)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<Movie>> GetAvailableAsync()
    {
        return await Set.AsNoTracking()
            .Include(m => m.Genre)
            .Where(m => m.IsAvailable)
            .ToListAsync();
    }

    public IQueryable<Movie> QueryWithGenre()
        => Set.Include(m => m.Genre);
}