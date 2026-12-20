using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.ViewModels;

namespace MovieRental.Services;

public class MovieService : IMovieService
{
    private readonly IMovieRepository _movies;
    private readonly IGenericRepository<Genre> _genres;
    private readonly IUnitOfWork<CatalogDbContext> _uow;

    public MovieService(
        IMovieRepository movies,
        IGenericRepository<Genre> genres,
        IUnitOfWork<CatalogDbContext> uow)
    {
        _movies = movies;
        _genres = genres;
        _uow = uow;
    }

    public Task<IReadOnlyList<Movie>> GetByChosenGenreAsync(Guid id)
        => _movies.GetByGenreAsync(id);

    public async Task<IReadOnlyList<Movie>> GetAllOrderedAsync()
    {
        return await _movies.QueryWithGenre()
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .ThenBy(m => m.Genre!.Name)
            .ToListAsync();
    }

    public Task<IReadOnlyList<Movie>> GetByGenreIdAsync(Guid id)
        => _movies.FindAsync(m => m.GenreId == id);

    private IQueryable<Movie> AvailablePage(Guid id, int page, int size)
    {
        if (page < 1 || size < 1)
            throw new ArgumentException("Pagination invalide.");

        return _movies.QueryWithGenre()
            .Where(m => m.IsAvailable && m.GenreId == id)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * size)
            .Take(size);
    }

    public async Task<IReadOnlyList<Movie>> GetAvailableByGenrePagedAsync(Guid id, int page, int size)
        => await AvailablePage(id, page, size).AsNoTracking().ToListAsync();

    public string GetAvailableByGenrePagedSql(Guid id, int page, int size)
        => AvailablePage(id, page, size).ToQueryString();

    // Version volontairement mauvaise : ToListAsync() trop tôt (exécution immédiate),
    // le filtre, le tri et la pagination se font en mémoire.
    public async Task<IReadOnlyList<Movie>> GetAvailableByGenreBadAsync(Guid id, int page, int size)
    {
        var all = await _movies.QueryWithGenre()
            .AsNoTracking()
            .ToListAsync();

        return all.Where(m => m.IsAvailable && m.GenreId == id)
            .OrderBy(m => m.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .ToList();
    }

    public string GetBadSql()
        => _movies.QueryWithGenre().ToQueryString();

    public async Task<IReadOnlyList<MovieListItemVm>> GetMovieListAsync()
    {
        return await _movies.Query()
            .AsNoTracking()
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<GenreCountVm>> GetMovieCountByGenreAsync()
    {
        var counts = await _movies.Query()
            .AsNoTracking()
            .GroupBy(m => m.GenreId)
            .Select(g => new { GenreId = g.Key, Count = g.Count() })
            .ToListAsync();

        var genres = await _genres.GetAllAsync();   // inclut les genres sans film

        return genres
            .Select(g => new GenreCountVm(
                g.Name,
                counts.FirstOrDefault(c => c.GenreId == g.Id)?.Count ?? 0))
            .OrderByDescending(x => x.MovieCount)
            .ToList();
    }

    public async Task<IReadOnlyList<MovieListItemVm>> SearchAsync(
        string? keyword, Guid? genreId, bool onlyAvailable)
    {
        var query = _movies.Query().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var k = keyword.Trim().ToLower();
            query = query.Where(m => m.Name.ToLower().Contains(k));   // insensible à la casse
        }

        if (genreId.HasValue)
            query = query.Where(m => m.GenreId == genreId.Value);

        if (onlyAvailable)
            query = query.Where(m => m.IsAvailable);

        return await query
            .OrderBy(m => m.Name)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable))
            .ToListAsync();
    }

    public async Task<bool> CanDeleteGenreAsync(Guid id)
        => !await _movies.Query().AnyAsync(m => m.GenreId == id);

    public async Task<MovieListItemVm?> GetDetailsAsync(Guid id)
    {
        return await _movies.Query()
            .AsNoTracking()
            .Where(m => m.Id == id)
            .Select(m => new MovieListItemVm(m.Id, m.Name, m.Genre!.Name, m.IsAvailable))
            .FirstOrDefaultAsync();
    }

    public Task<Movie?> GetByIdAsync(Guid id)
        => _movies.GetByIdAsync(id);

    public async Task CreateAsync(Movie movie)
    {
        movie.Id = Guid.NewGuid();
        await _movies.AddAsync(movie);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(Movie movie)
    {
        var existing = await _movies.GetByIdAsync(movie.Id)
            ?? throw new KeyNotFoundException("Film introuvable.");

        existing.Name = movie.Name;
        existing.GenreId = movie.GenreId;
        existing.IsAvailable = movie.IsAvailable;

        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return;

        _movies.Remove(movie);
        await _uow.SaveChangesAsync();
    }
}