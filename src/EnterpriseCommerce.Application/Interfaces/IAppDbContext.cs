using Microsoft.EntityFrameworkCore;
using EnterpriseCommerce.Domain.Entities;

namespace EnterpriseCommerce.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<Product> Products { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
