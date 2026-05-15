namespace Shopping.Web.Services;

public interface IOrderingService
{
    // For Admin/Dashboard: Get everything in the database
    [Get("/ordering-service/orders/all?pageIndex={pageIndex}&pageSize={pageSize}")]
    Task<GetOrdersResponse> GetOrders(int? pageIndex = 1, int? pageSize = 10);

    // For "My Orders": Uses the Token to find orders for the logged-in user
    [Get("/ordering-service/orders")]
    Task<GetOrdersByNameResponse> GetOrdersByName();

    // For searching orders by a specific Customer ID
    [Get("/ordering-service/orders/customer/{customerId}")]
    Task<GetOrdersByCustomerResponse> GetOrdersByCustomer(Guid customerId);
}  