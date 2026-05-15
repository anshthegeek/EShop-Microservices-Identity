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
    public string Color { get; set; } = "Black"; // Default value

    [BindProperty]
    public int Quantity { get; set; } = 1; // Default value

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

    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
    {
        logger.LogInformation("Add to cart button clicked for ProductId: {ProductId}", productId);

        // 1. Security Check
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

        // 2. Fetch Product (Ensure the Guid isn't empty)
        var productResponse = await catalogService.GetProduct(productId);
        if (productResponse?.Product == null)
        {
            logger.LogWarning("Could not find product with ID: {ProductId}", productId);
            return RedirectToPage("Error");
        }

        // 3. Load user basket using the shared identity logic
        var basket = await basketService.LoadUserBasket(httpContextAccessor);

        // 4. Add item with bound properties
        basket.Items.Add(new ShoppingCartItemModel
        {
            ProductId = productId,
            ProductName = productResponse.Product.Name,
            Price = productResponse.Product.Price,
            Quantity = Quantity > 0 ? Quantity : 1,
            Color = string.IsNullOrEmpty(Color) ? "Black" : Color
        });

        // 5. CRITICAL: Save to the API
        await basketService.StoreBasket(new StoreBasketRequest(basket));

        return RedirectToPage("Cart");
    }
}