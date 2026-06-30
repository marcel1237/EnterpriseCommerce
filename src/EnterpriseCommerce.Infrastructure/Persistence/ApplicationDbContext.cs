using Microsoft.EntityFrameworkCore;
using EnterpriseCommerce.Domain.Entities;

namespace EnterpriseCommerce.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
}