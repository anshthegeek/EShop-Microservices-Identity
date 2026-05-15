namespace Shopping.Web.Pages;

public class IndexModel(
    ICatalogService catalogService,
    IBasketService basketService,
    ILogger<IndexModel> logger,
    IHttpContextAccessor httpContextAccessor) : PageModel // 1. Added Accessor
{
    public IEnumerable<ProductModel> ProductList { get; set; } = new List<ProductModel>();

    public async Task<IActionResult> OnGetAsync()
    {
        logger.LogInformation("Index page visited");
        var result = await catalogService.GetProducts();
        ProductList = result.Products;
        return Page();
    }

    public async Task<IActionResult> OnPostAddToCartAsync(Guid productId)
    {
        // 2. Check if user is logged in before adding to cart
        if (!User.Identity.IsAuthenticated)
        {
            return RedirectToPage("/Account/Login");
        }

        logger.LogInformation("Add to cart button clicked for Product: {ProductId}", productId);

        // 3. Get Product Details
        var productResponse = await catalogService.GetProduct(productId);

        // 4. Load the basket using the Accessor (this pulls the real username from the JWT)
        var basket = await basketService.LoadUserBasket(httpContextAccessor);

        basket.Items.Add(new ShoppingCartItemModel
        {
            ProductId = productId,
            ProductName = productResponse.Product.Name,
            Price = productResponse.Product.Price,
            Quantity = 1,
            Color = "Black"
        });

        // 5. Store the basket (TokenHandler automatically attaches the JWT token here)
        await basketService.StoreBasket(new StoreBasketRequest(basket));

        return RedirectToPage("Cart");
    }
}