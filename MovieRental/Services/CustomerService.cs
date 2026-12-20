using Microsoft.AspNetCore.Identity;
using MovieRental.Data;
using MovieRental.Models;
using MovieRental.Repositories;

namespace MovieRental.Services;

public class CustomerService : ICustomerService
{
    private readonly IGenericRepository<Customer> _customers;
    private readonly IUnitOfWork<CatalogDbContext> _uow;
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomerService(
        IGenericRepository<Customer> customers,
        IUnitOfWork<CatalogDbContext> uow,
        UserManager<ApplicationUser> userManager)
    {
        _customers = customers;
        _uow = uow;
        _userManager = userManager;
    }

    public async Task<Guid> EnsureCustomerAsync(ApplicationUser user)
    {
        if (user.CustomerId.HasValue)
            return user.CustomerId.Value;

        var email = user.Email ?? user.UserName
            ?? throw new InvalidOperationException("Email manquant.");

        var customer = (await _customers.FindAsync(
            c => c.Email == email)).FirstOrDefault();

        if (customer is null)
        {
            customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = email,
                Email = email
            };

            await _customers.AddAsync(customer);
            await _uow.SaveChangesAsync();
        }

        user.CustomerId = customer.Id;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        return customer.Id;
    }
}