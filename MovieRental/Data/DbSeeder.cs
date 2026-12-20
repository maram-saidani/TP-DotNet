using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MovieRental.Models;

namespace MovieRental.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");
        var config = sp.GetRequiredService<IConfiguration>();

        // Migrations des 3 bases
        var catalog = sp.GetRequiredService<CatalogDbContext>();
        await catalog.Database.MigrateAsync();
        await sp.GetRequiredService<RentalDbContext>().Database.MigrateAsync();
        await sp.GetRequiredService<AppIdentityDbContext>().Database.MigrateAsync();

        // Rôles
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "Customer" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Admin : e-mail et mot de passe lus depuis User Secrets / variables d'environnement
        //   dotnet user-secrets set "Seed:AdminEmail" "..."
        //   dotnet user-secrets set "Seed:AdminPassword" "..."
        var email = config["Seed:AdminEmail"];
        var password = config["Seed:AdminPassword"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning("Seed:AdminEmail / Seed:AdminPassword absents : compte admin non créé.");
        }
        else
        {
            var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();

            if (await userManager.FindByEmailAsync(email) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true,
                    City = "Tunis"
                };

                var result = await userManager.CreateAsync(admin, password);

                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
                else
                    logger.LogError("Création admin échouée : {Errors}",
                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }
            
        }

        // Données de démonstration (seulement si le catalogue est vide)
        if (!await catalog.Genres.AnyAsync())
        {
            var action = new Genre { Id = Guid.NewGuid(), Name = "Action" };
            var comedie = new Genre { Id = Guid.NewGuid(), Name = "Comédie" };
            var drame = new Genre { Id = Guid.NewGuid(), Name = "Drame" };
            var vide = new Genre { Id = Guid.NewGuid(), Name = "Western" }; // genre sans film

            catalog.Genres.AddRange(action, comedie, drame, vide);

            catalog.Movies.AddRange(
                new Movie { Id = Guid.NewGuid(), Name = "Gladiator", GenreId = action.Id },
                new Movie { Id = Guid.NewGuid(), Name = "Matrix", GenreId = action.Id },
                new Movie { Id = Guid.NewGuid(), Name = "Intouchables", GenreId = comedie.Id },
                new Movie { Id = Guid.NewGuid(), Name = "La Vie est belle", GenreId = drame.Id });

            await catalog.SaveChangesAsync();
        }
    }
}