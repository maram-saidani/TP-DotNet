using MovieRental.Models;

namespace MovieRental.Services;

public interface IGenreService
{
    Task<IReadOnlyList<Genre>> GetAllAsync();
    Task<Genre?> GetByIdAsync(Guid id);
    Task CreateAsync(string name);
    Task UpdateAsync(Guid id, string name);
    Task<bool> DeleteAsync(Guid id);
}