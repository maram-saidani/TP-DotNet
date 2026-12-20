using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MovieRental.Models;
using MovieRental.Services;

namespace MovieRental.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly IRentalService _rentals;
    private readonly ICustomerService _customers;
    private readonly UserManager<ApplicationUser> _userManager;

    public RentalController(
        IRentalService rentals,
        ICustomerService customers,
        UserManager<ApplicationUser> userManager)
    {
        _rentals = rentals;
        _customers = customers;
        _userManager = userManager;
    }

    // Création paresseuse du Customer si l'inscription ne l'a pas créé (Q8)
    private async Task<Guid> GetCustomerIdAsync()
    {
        var user = await _userManager.GetUserAsync(User)
            ?? throw new UnauthorizedAccessException();

        return await _customers.EnsureCustomerAsync(user);
    }

    // POST /Rental/Louer/{movieId}
    [HttpPost("Rental/Louer/{movieId:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Louer(Guid movieId)
    {
        var result = await _rentals.RentAsync(await GetCustomerIdAsync(), movieId);

        TempData[result.Success ? "Success" : "Error"] = result.Message;

        return result.Success
            ? RedirectToAction(nameof(MesLocations))
            : RedirectToAction("Index", "Movie");
    }

    public async Task<IActionResult> MesLocations()
    {
        var id = await GetCustomerIdAsync();
        return View(await _rentals.GetRentalHistoryAsync(id));
    }

    // Q11 : le contrôle de propriété est fait dans le service (customerId + rentalId)
    public async Task<IActionResult> Details(int id)
    {
        var customerId = await GetCustomerIdAsync();
        var rental = await _rentals.GetDetailsAsync(customerId, id);

        return rental is null ? NotFound() : View(rental);
    }
}