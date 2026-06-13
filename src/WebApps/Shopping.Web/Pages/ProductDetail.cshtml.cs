using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Shopping.Web.Models;
using Shopping.Web.Services;

namespace Shopping.Web.Pages;

public class ProductDetailModel(
    ICatalogService catalogService,
    IBasketService basketService,
    ILogger<ProductDetailModel> logger,
    IHttpContextAccessor httpContextAccessor)
    : PageModel
{
    public ProductModel Product { get; set; } = default!;

    [BindProperty]
    public string Color { get; set; } = "Black";

    [BindProperty]
    public int Quantity { get; set; } = 1;

    public async Task<IActionResult> OnGetAsync(Guid productId)
    {
        var response = await catalogService.GetProduct(productId);

        if (response?.Product == null)
        {
            return RedirectToPage("Error");
        }

        Product = response.Product;
        return Page();
    }

    // 🌟 FIXED: Accepting dynamic inputs from the HTML form post payload
    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId, string productName, decimal price)
    {
        logger.LogInformation("Add to cart button clicked for Product: {ProductName} ({ProductId})", productName, productId);

        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

        var basket = await basketService.LoadUserBasket(httpContextAccessor);

        // Add item using parameters populated by the form values
        basket.Items.Add(new ShoppingCartItemModel
        {
            ProductId = productId,
            ProductName = productName,
            Price = price,
            Quantity = Quantity > 0 ? Quantity : 1,
            Color = string.IsNullOrEmpty(Color) ? "Black" : Color
        });

        await basketService.StoreBasket(new StoreBasketRequest(basket));

        return RedirectToPage("Cart");
    }
}