using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;

using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;
using MovieRental.Services;


var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("AppIdentityDbContext") ?? throw new InvalidOperationException("Connection string 'AppIdentityDbContext' not found.");

// 1. MVC + Razor Pages (pages Identity)
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();

// 2. SQL Server : 3 bases
var cs = builder.Configuration.GetSection("ConnectionStrings");

builder.Services.AddDbContext<CatalogDbContext>(o => o.UseSqlServer(cs["Catalog"]));
builder.Services.AddDbContext<RentalDbContext>(o => o.UseSqlServer(cs["Rental"]));
builder.Services.AddDbContext<AppIdentityDbContext>(o => o.UseSqlServer(cs["Identity"]));

// 3. MongoDB
builder.Services.AddSingleton<IMongoClient>(_ => new MongoClient(cs["Mongo"]));
builder.Services.AddSingleton(sp =>
    sp.GetRequiredService<IMongoClient>().GetDatabase("MovieRentalReviews"));
builder.Services.AddScoped<IReviewRepository, MongoReviewRepository>();

// 4. Repositories génériques (un par contexte -> Q1)
builder.Services.AddScoped<IGenericRepository<Genre>, GenericRepository<CatalogDbContext, Genre>>();
builder.Services.AddScoped<IGenericRepository<Customer>, GenericRepository<CatalogDbContext, Customer>>();
// avant : builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<DbContext, Rental>>();
//apres : correction de exception InvalidOperationException
builder.Services.AddScoped<IGenericRepository<Rental>, GenericRepository<RentalDbContext, Rental>>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();

// 5. Unit of Work (Q2)
builder.Services.AddScoped(typeof(IUnitOfWork<>), typeof(UnitOfWork<>));

// 6. Services (scoped : Q5)
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IGenreService, GenreService>();
builder.Services.AddScoped<IRentalService, RentalService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

// 7. Identity
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
});

builder.Services.AddDefaultIdentity<ApplicationUser>(o =>
        o.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();



var app = builder.Build();

// 8. Migrations + seed (rôles, admin, données de démo)
await DbSeeder.SeedAsync(app.Services);

// 9. Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStatusCodePages();

app.UseRouting();


app.UseAuthentication();   // AVANT UseAuthorization (Q7)
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
        name: "default",
        pattern: "{controller=Movie}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages().WithStaticAssets();

app.Run();