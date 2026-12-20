using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services;

public class GenreService : IGenreService
{
    private readonly IGenericRepository<Genre> _genres;
    private readonly IMovieService _movies;
    private readonly IUnitOfWork<CatalogDbContext> _uow;

    public GenreService(
        IGenericRepository<Genre> genres,
        IMovieService movies,
        IUnitOfWork<CatalogDbContext> uow)
    {
        _genres = genres;
        _movies = movies;
        _uow = uow;
    }

    public async Task<IReadOnlyList<Genre>> GetAllAsync()
    {
        return (await _genres.GetAllAsync())
            .OrderBy(g => g.Name)
            .ToList();
    }

    public Task<Genre?> GetByIdAsync(Guid id)
        => _genres.GetByIdAsync(id);

    public async Task CreateAsync(string name)
    {
        await _genres.AddAsync(new Genre
        {
            Id = Guid.NewGuid(),
            Name = name
        });

        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(Guid id, string name)
    {
        var genre = await _genres.GetByIdAsync(id)
            ?? throw new KeyNotFoundException("Genre introuvable.");

        genre.Name = name;

        await _uow.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        if (!await _movies.CanDeleteGenreAsync(id))
            return false;

        var genre = await _genres.GetByIdAsync(id);

        if (genre is null)
            return false;

        _genres.Remove(genre);
        await _uow.SaveChangesAsync();

        return true;
    }
}