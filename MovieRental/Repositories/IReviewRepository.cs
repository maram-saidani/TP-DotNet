using MovieRental.Models;

namespace MovieRental.Repositories;

public interface IReviewRepository
{
    Task<IReadOnlyList<Review>> GetByMovieAsync(Guid movieId);

    Task AddAsync(Review review);
}