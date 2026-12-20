using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize(Roles = "Admin")]
public class GenreController : Controller
{
    private readonly IGenreService _genres;

    public GenreController(IGenreService genres)
    {
        _genres = genres;
    }

    public async Task<IActionResult> Index()
        => View(await _genres.GetAllAsync());

    public IActionResult Create()
        => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return View();

        await _genres.CreateAsync(name.Trim());
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(Guid id)
    {
        var genre = await _genres.GetByIdAsync(id);

        return genre is null ? NotFound() : View(genre);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest();

        await _genres.UpdateAsync(id, name.Trim());

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id)
    {
        var deleted = await _genres.DeleteAsync(id);

        if (!deleted)
            TempData["Error"] = "Impossible de supprimer ce genre.";

        return RedirectToAction(nameof(Index));
    }
}