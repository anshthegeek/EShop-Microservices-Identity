using BuildingBlocks.Pagination;
using Ordering.Application.Orders.Queries.GetOrders;
namespace Oredering.Api.Endpoints; // Corrected namespace typo

//- Accepts pagination parameters (pageIndex, pageSize).
//- Constructs a GetOrdersQuery with these parameters.
//- Retrieves the data and returns it in a paginated format.

public record GetOrdersResponse(PaginatedResult<OrderDto> Orders);

public class GetOrders : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Route changed to "/orders/all" to distinguish from the personal "/orders" endpoint
        app.MapGet("/orders/all", async ([AsParameters] PaginationRequest request, ISender sender) =>
        {
            // Sends the pagination request (e.g., pageIndex: 0, pageSize: 10) to the handler
            var result = await sender.Send(new GetOrdersQuery(request));

            // Map the paginated result to our response DTO
            var response = result.Adapt<GetOrdersResponse>();

            return Results.Ok(response);
        })
        .WithName("GetOrders")
        .Produces<GetOrdersResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .WithSummary("Get All Orders Paginated")
        .WithDescription("Retrieves a paginated list of all orders. Useful for admin dashboards.")
        .RequireAuthorization();
    }
}      