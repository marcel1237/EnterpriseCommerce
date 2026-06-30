using System;

namespace EnterpriseCommerce.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public int StockQuantity { get; private set; }

    public Product(string name, decimal price, int stockQuantity)
    {
        Name = name;
        Price = price;
        StockQuantity = stockQuantity;
    }

    private Product() { } // EF Core
}
