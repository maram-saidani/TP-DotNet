namespace MovieRental.ViewModels;

public record RentalHistoryItem(
    int Id,
    string MovieTitle,
    DateTime RentedAt
);