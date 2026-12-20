using Microsoft.EntityFrameworkCore;
using MovieRental.Models;

namespace MovieRental.Data;

public class RentalDbContext : DbContext
{
    public RentalDbContext(
        DbContextOptions<RentalDbContext> options)
        : base(options)
    {
    }

    public DbSet<Rental> Rentals => Set<Rental>();
}