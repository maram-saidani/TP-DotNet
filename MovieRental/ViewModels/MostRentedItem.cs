namespace MovieRental.ViewModels;

public record MostRentedItem(
    string Title,
    int RentalCount
);