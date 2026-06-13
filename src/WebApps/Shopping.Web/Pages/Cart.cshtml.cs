namespace Shopping.Web.Pages;

public class CartModel(
    IBasketService basketService,
    ILogger<CartModel> logger,
    IHttpContextAccessor httpContextAccessor)
    : PageModel
{
    public ShoppingCartModel Cart { get; set; } = new();

    public async Task<IActionResult> OnGetAsync()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

        // Load the basket using the identity provided by the accessor
        Cart = await basketService.LoadUserBasket(httpContextAccessor);

        return Page();
    }

    public async Task<IActionResult> OnPostRemoveToCartAsync(Guid productId)
    {
        var currentBasket = await basketService.LoadUserBasket(httpContextAccessor);

        currentBasket.Items.RemoveAll(x => x.ProductId == productId);

        await basketService.StoreBasket(new StoreBasketRequest(currentBasket));

        return RedirectToPage();
    }
}   