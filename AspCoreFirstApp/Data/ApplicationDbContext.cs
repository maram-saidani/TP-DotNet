using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Movie>()
          .HasOne(m => m.Genre)
          .WithMany(g => g.Movies)
          .HasForeignKey(m => m.GenreId)
          .OnDelete(DeleteBehavior.Restrict);

        var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seed", "genres.json");
        var genres = JsonSerializer.Deserialize<List<Genre>>(
            File.ReadAllText(path),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? new List<Genre>();
        mb.Entity<Genre>().HasData(genres);

        mb.Entity<Movie>().HasData(
            new Movie { Id = 1, Name = "Inception", GenreId = 3, IsAvailable = true },
            new Movie { Id = 2, Name = "Gladiator", GenreId = 1, IsAvailable = true },
            new Movie { Id = 3, Name = "Interstellar", GenreId = 3, IsAvailable = true });
    }
}