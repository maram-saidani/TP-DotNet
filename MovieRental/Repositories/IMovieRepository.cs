using MovieRental.Models;

namespace MovieRental.Repositories;

public interface IMovieRepository : IGenericRepository<Movie>
{
    Task<IReadOnlyList<Movie>> GetByGenreAsync(Guid genreId);

    Task<IReadOnlyList<Movie>> GetAvailableAsync();

    IQueryable<Movie> QueryWithGenre();
}