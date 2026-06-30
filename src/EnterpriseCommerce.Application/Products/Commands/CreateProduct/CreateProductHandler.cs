using EnterpriseCommerce.Domain.Entities;
using EnterpriseCommerce.Application.Interfaces;
using MediatR;

namespace EnterpriseCommerce.Application.Products.Commands.CreateProduct;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly IAppDbContext _context;

    public CreateProductHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product(
            request.Name,
            request.Price,
            request.StockQuantity
        );

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        return product.Id;
    }
}
