using E_Commerce.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Data;

public class StoreIdentityDbContext : IdentityDbContext<ApplicationUser>
{
    public StoreIdentityDbContext(DbContextOptions<StoreIdentityDbContext> options)
        : base(options) { }

    public DbSet<Address> Addresses => Set<Address>();
}
