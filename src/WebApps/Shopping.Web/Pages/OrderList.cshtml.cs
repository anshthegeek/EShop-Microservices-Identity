namespace Shopping.Web.Pages;

public class OrderListModel(
    IOrderingService orderingService,
    ILogger<OrderListModel> logger)
    : PageModel
{
    public IEnumerable<OrderModel> Orders { get; set; } = new List<OrderModel>();

    public async Task<IActionResult> OnGetAsync()
    {
        // 1. Ensure the user is logged in
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToPage("/Account/Login");
        }

        try
        {
            // 2. Call the service. No ID or Name passed manually!
            // The TokenHandler automatically attaches the 'vinayak' or 'mohan' token.
            var response = await orderingService.GetOrdersByName();

            // 3. Bind the list to the UI
            Orders = response.Orders ?? new List<OrderModel>();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching orders for authenticated user.");
            Orders = new List<OrderModel>();
        }

        return Page();
    }
}