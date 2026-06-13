namespace Shopping.Web.Models.Basket;

public class ShoppingCartModel
{
    public string UserName { get; set; } = default!;
    public List<ShoppingCartItemModel> Items { get; set; } = new();
    
    // FIXED: Converted to a standard auto-property so it can receive 
    // the true backend-calculated, discounted total price from the Basket.API JSON payload.
    public decimal TotalPrice { get; set; }
}

public class ShoppingCartItemModel
{
    public int Quantity { get; set; } = default!;
    public string Color { get; set; } = default!;
    public decimal Price { get; set; } = default!;
    public Guid ProductId { get; set; } = default!;
    public string ProductName { get; set; } = default!;
}

// Wrapper classes for API request/response matching contracts
public record GetBasketResponse(ShoppingCartModel Cart);

public record StoreBasketRequest(ShoppingCartModel Cart);

// FIXED: Included the Cart object within the response structure so that 
// updates to individual item prices and final calculation totals sync perfectly with the UI.
public record StoreBasketResponse(string UserName, ShoppingCartModel Cart);

public record DeleteBasketResponse(bool IsSuccess);