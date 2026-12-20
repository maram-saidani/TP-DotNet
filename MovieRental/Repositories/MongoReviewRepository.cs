using MongoDB.Driver;
using MovieRental.Models;

namespace MovieRental.Repositories;

public class MongoReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _collection;

    public MongoReviewRepository(IMongoDatabase database)
    {
        _collection = database.GetCollection<Review>("reviews");
    }

    public async Task<IReadOnlyList<Review>> GetByMovieAsync(Guid movieId)
    {
        return await _collection
            .Find(r => r.MovieId == movieId.ToString())
            .ToListAsync();
    }

    public Task AddAsync(Review review)
    {
        return _collection.InsertOneAsync(review);
    }
}