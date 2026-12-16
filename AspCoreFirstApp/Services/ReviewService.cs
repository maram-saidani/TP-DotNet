using Microsoft.Extensions.Options;
using MongoDB.Driver;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IOptions<MongoSettings> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        var db = client.GetDatabase(options.Value.Database);
        _reviews = db.GetCollection<Review>("reviews");
    }

    // 1. Tous les avis d'un film
    public async Task<List<Review>> GetByMovieAsync(int movieId) =>
        await _reviews.Find(r => r.MovieId == movieId)
                      .SortByDescending(r => r.CreatedAt)
                      .ToListAsync();

    // 2. Insérer un avis
    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);

    // 3. Moyenne des notes
    public async Task<double> GetAverageAsync(int movieId)
    {
        var ratings = await _reviews.Find(r => r.MovieId == movieId)
                                    .Project(r => r.Rating)
                                    .ToListAsync();
        return ratings.Count == 0 ? 0 : ratings.Average();
    }
}