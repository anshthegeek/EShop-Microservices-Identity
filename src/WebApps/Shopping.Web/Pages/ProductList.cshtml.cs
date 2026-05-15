namespace Shopping.Web.Pages;

public class ProductListModel(
    ICatalogService catalogService,
    IBasketService basketService,
    ILogger<ProductListModel> logger,
    IHttpContextAccessor httpContextAccessor)
    : PageModel
{
    public IEnumerable<string> CategoryList { get; set; } = [];
    public IEnumerable<ProductModel> ProductList { get; set; } = [];

    [BindProperty(SupportsGet = true)]
    public string SelectedCategory { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(string categoryName)
    {
        var response = await catalogService.GetProducts();

        // Added null check for Products list
        CategoryList = response?.Products?.SelectMany(p => p.Category).Distinct() ?? Enumerable.Empty<string>();

        if (!string.IsNullOrWhiteSpace(categoryName))
        {
            ProductList = response?.Products?.Where(p => p.Category.Contains(categoryName)) ?? Enumerable.Empty<ProductModel>();
            SelectedCategory = categoryName;
        }
        else
        {
            ProductList = response?.Products ?? Enumerable.Empty<ProductModel>();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
    {
        logger.LogInformation("Add to cart button clicked for ProductId: {ProductId}", productId);

        // 1. Security Check: Ensure user is logged in
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

        // 2. Fetch Product Details
        var productResponse = await catalogService.GetProduct(productId);
        if (productResponse?.Product == null)
        {
            logger.LogWarning("Product {ProductId} not found", productId);
            return RedirectToPage("Error");
        }

        // 3. Load user's specific basket using the accessor logic in IBasketService
        var basket = await basketService.LoadUserBasket(httpContextAccessor);

        // 4. Update the local basket list
        basket.Items.Add(new ShoppingCartItemModel
        {
            ProductId = productId,
            ProductName = productResponse.Product.Name,
            Price = productResponse.Product.Price,
            Quantity = 1,
            Color = "Black"
        });

        // 5. CRITICAL: Persist the changes back to the Basket.API
        // This ensures the data is saved in Redis/Postgres before the redirect
        await basketService.StoreBasket(new StoreBasketRequest(basket));

        logger.LogInformation("Product successfully added. Redirecting to Cart.");

        return RedirectToPage("Cart");
    }
}