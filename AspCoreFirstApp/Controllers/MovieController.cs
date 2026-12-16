using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Data;
using AspCoreFirstApp.Models;
using AspCoreFirstApp.Services;

namespace AspCoreFirstApp.Controllers;

public class MovieController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly RentalDbContext _rentalDb;
    private readonly RentalService _rentalService;

    private readonly ReviewService _reviews;

    public MovieController(ApplicationDbContext db, RentalDbContext rentalDb,
                           RentalService rentalService, ReviewService reviews)
    {
        _db = db;
        _rentalDb = rentalDb;
        _rentalService = rentalService;
        _reviews = reviews;
    }
    public async Task<IActionResult> Index()
    {
        var movies = await _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .ToListAsync();
        return View(movies);
    }

    public async Task<IActionResult> Details(int id)
    {
        var movie = await _db.Movies
            .AsNoTracking()
            .Include(m => m.Genre)
            .FirstOrDefaultAsync(m => m.Id == id);
        if (movie == null) return NotFound();

        var customers = await _rentalDb.Customers.AsNoTracking().OrderBy(c => c.Name).ToListAsync();

        var vm = new MovieDetailsViewModel
        {
            Movie = movie,
            Reviews = await _reviews.GetByMovieAsync(id),
            AverageRating = await _reviews.GetAverageAsync(id),
            Customers = new SelectList(customers, "Id", "Name")
        };
        return View(vm);
    }

    public async Task<IActionResult> Create()
    {
        await LoadGenres();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,GenreId")] Movie movie)
    {
        if (!ModelState.IsValid)
        {
            await LoadGenres(movie.GenreId);
            return View(movie);
        }

        movie.IsAvailable = true;
        _db.Movies.Add(movie);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int movieId, int customerId)
    {
        var (ok, error) = await _rentalService.RentAsync(movieId, customerId);
        if (ok) TempData["Success"] = "Location effectuée.";
        else TempData["Error"] = error;
        return RedirectToAction(nameof(Details), new { id = movieId });
    }

    private async Task LoadGenres(int? selected = null)
    {
        var genres = await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync();
        ViewBag.Genres = new SelectList(genres, "Id", "Name", selected);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReview(
    [Bind("MovieId,Author,Rating,Comment,IsSpoiler,Language")] Review review, string? tags)
    {
        if (review.Rating < 1 || review.Rating > 5 || string.IsNullOrWhiteSpace(review.Author))
        {
            TempData["Error"] = "Auteur obligatoire et note comprise entre 1 et 5.";
            return RedirectToAction(nameof(Details), new { id = review.MovieId });
        }

        review.Tags = (tags ?? "")
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        review.CreatedAt = DateTime.UtcNow;

        await _reviews.AddAsync(review);
        return RedirectToAction(nameof(Details), new { id = review.MovieId });
    }
}