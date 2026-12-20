using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize(Roles = "Admin")]
public class DiagController : Controller
{
    private readonly IMovieService _movies;

    public DiagController(IMovieService movies) => _movies = movies;

    // /Diag/Sql?genreId=<guid>&page=1&size=5
    public IActionResult Sql(Guid genreId, int page = 1, int size = 5)
    {
        var text =
            "=== BONNE VERSION (Where/OrderBy/Skip/Take avant ToList) ===\n" +
            _movies.GetAvailableByGenrePagedSql(genreId, page, size) +
            "\n\n=== MAUVAISE VERSION (ToList trop tôt : tout le catalogue est chargé) ===\n" +
            _movies.GetBadSql();

        return Content(text, "text/plain");
    }
}