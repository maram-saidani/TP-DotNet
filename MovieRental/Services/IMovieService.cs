using MovieRental.Models;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public interface IMovieService
{
    Task<IReadOnlyList<Movie>> GetByChosenGenreAsync(Guid genreId);
    Task<IReadOnlyList<Movie>> GetAllOrderedAsync();
    Task<IReadOnlyList<Movie>> GetByGenreIdAsync(Guid genreId);

    Task<IReadOnlyList<Movie>> GetAvailableByGenrePagedAsync(Guid genreId, int page, int size);
    string GetAvailableByGenrePagedSql(Guid genreId, int page, int size);

    Task<IReadOnlyList<Movie>> GetAvailableByGenreBadAsync(Guid genreId, int page, int size);
    string GetBadSql();

    Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync();
    Task<IReadOnlyList<GenreCountVm>> GetMovieCountByGenreAsync();
    Task<IReadOnlyList<MovieListItemVm>> SearchAsync(string? keyword, Guid? genreId, bool onlyAvailable);
    Task<bool> CanDeleteGenreAsync(Guid genreId);

    Task<MovieListItemVm?> GetDetailsAsync(Guid id);   // NOUVEAU
    Task<Movie?> GetByIdAsync(Guid id);
    Task CreateAsync(Movie movie);
    Task UpdateAsync(Movie movie);
    Task DeleteAsync(Guid id);
}