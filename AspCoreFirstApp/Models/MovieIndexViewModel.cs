// Models/MovieIndexViewModel.cs  (tri + pagination)
namespace AspCoreFirstApp.Models;

public class MovieIndexViewModel
{
    public List<Movie> Movies { get; set; } = new();
    public string SortOrder { get; set; } = "name";
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 5;
    public int TotalPages { get; set; }
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public string NameSort => SortOrder == "name" ? "name_desc" : "name";
    public string GenreSort => SortOrder == "genre" ? "genre_desc" : "genre";
}