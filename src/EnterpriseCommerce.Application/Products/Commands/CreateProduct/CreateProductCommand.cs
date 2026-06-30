using MediatR;

namespace EnterpriseCommerce.Application.Products.Commands.CreateProduct;

public record CreateProductCommand(string Name, decimal Price, int StockQuantity) : IRequest<Guid>;
