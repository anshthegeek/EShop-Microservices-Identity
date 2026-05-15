
namespace Ordering.Domain.Models;

public class Product:Entity<ProductId>
{
    public string Name { get; private set; } = default!;
    public decimal Price { get; private set; } = default!;

    public static Product Create(ProductId id, string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price); 

        var product = new Product
        {
            Id = id,
            Name = name,
            Price = price
        };
        return product;
    }

    public void Update(string name, decimal price)
    {
        // You can add validation logic here for your startup
        // e.g., Ensuring price doesn't drop below a certain threshold
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(price);

        Name = name;
        Price = price;
    }
}
 