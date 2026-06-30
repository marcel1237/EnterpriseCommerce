using Microsoft.EntityFrameworkCore;
using EnterpriseCommerce.Domain.Entities;
using EnterpriseCommerce.Application.Interfaces;

namespace EnterpriseCommerce.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => base.SaveChangesAsync(cancellationToken);
}
