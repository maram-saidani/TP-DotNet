using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize(Roles = "Admin")]
public class MovieController : Controller
{
    private readonly IMovieService _movies;
    private readonly IGenreService _genres;

    public MovieController(IMovieService movies, IGenreService genres)
    {
        _movies = movies;
        _genres = genres;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(
        string? keyword, Guid? genreId, bool onlyAvailable = false)
    {
        ViewBag.Genres = new SelectList(await _genres.GetAllAsync(), "Id", "Name", genreId);
        ViewBag.Keyword = keyword;
        ViewBag.OnlyAvailable = onlyAvailable;

        return View(await _movies.SearchAsync(keyword, genreId, onlyAvailable));
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(Guid id)
    {
        var movie = await _movies.GetDetailsAsync(id);
        return movie is null ? NotFound() : View(movie);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Genres = new SelectList(await _genres.GetAllAsync(), "Id", "Name");
        return View(new Movie());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Movie movie)
    {
        ModelState.Remove(nameof(Movie.Genre));
        ModelState.Remove(nameof(Movie.RowVersion));

        if (!ModelState.IsValid)
        {
            ViewBag.Genres = new SelectList(await _genres.GetAllAsync(), "Id", "Name");
            return View(movie);
        }

        await _movies.CreateAsync(movie);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var movie = await _movies.GetByIdAsync(id);
        if (movie is null) return NotFound();

        ViewBag.Genres = new SelectList(
            await _genres.GetAllAsync(), "Id", "Name", movie.GenreId);

        return View(movie);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Movie movie)
    {
        ModelState.Remove(nameof(Movie.Genre));
        ModelState.Remove(nameof(Movie.RowVersion));

        if (!ModelState.IsValid)
        {
            ViewBag.Genres = new SelectList(
                await _genres.GetAllAsync(), "Id", "Name", movie.GenreId);
            return View(movie);
        }

        await _movies.UpdateAsync(movie);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _movies.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}