namespace MovieRental.ViewModels;

public record MovieListItemVm(
    Guid Id,
    string Name,
    string GenreName,
    bool IsAvailable
);