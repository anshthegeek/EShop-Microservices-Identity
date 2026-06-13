namespace Basket.API.Models;

public class ShoppingCart
{
    public string UserName { get; set; } = default!;
    public List<ShoppingCartItem> Items { get; set; } = new();
    public decimal TotalPrice { get; set; }
    public ShoppingCart(string userName)
    {
        UserName = userName;
    }

    // Required for Mapping
    public ShoppingCart()
    {

    }
}
