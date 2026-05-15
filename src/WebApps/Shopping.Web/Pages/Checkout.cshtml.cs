namespace Shopping.Web.Pages
{
    // 1. Add IHttpContextAccessor to the Primary Constructor
    public class CheckoutModel
        (IBasketService basketService, ILogger<CheckoutModel> logger, IHttpContextAccessor httpContextAccessor)
        : PageModel
    {
        [BindProperty]
        public BasketCheckoutModel Order { get; set; } = default!;
        public ShoppingCartModel Cart { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            // 2. Security Check: Only allow logged-in users
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/Account/Login");
            }

            // 3. Pass the accessor to load the specific user's cart
            Cart = await basketService.LoadUserBasket(httpContextAccessor);

            return Page();
        }

        public async Task<IActionResult> OnPostCheckOutAsync()
        {
            logger.LogInformation("Checkout button clicked");

            // 4. Pass the accessor here as well
            Cart = await basketService.LoadUserBasket(httpContextAccessor);

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // 5. In a real startup, you'd get the CustomerId from the User Claims
            // For now, we use your existing logic but tie it to the real UserName
            Order.CustomerId = new Guid("58c49479-ec65-4de2-86e7-033c546291aa");
            Order.UserName = Cart.UserName;
            Order.TotalPrice = Cart.TotalPrice;

            // 6. This call will now include the Bearer Token automatically thanks to TokenHandler
            await basketService.CheckoutBasket(new CheckoutBasketRequest(Order));

            return RedirectToPage("Confirmation", "OrderSubmitted");
        }
    }
}