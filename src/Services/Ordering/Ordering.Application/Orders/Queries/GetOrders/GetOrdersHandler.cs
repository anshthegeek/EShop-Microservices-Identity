using Ordering.Application.Extensions;
using Ordering.Application.Data;
using Microsoft.EntityFrameworkCore;
using BuildingBlocks.Pagination;

namespace Ordering.Application.Orders.Queries.GetOrders;

public class GetOrdersHandler(IApplicationDbContext dbContext)
    : IQueryHandler<GetOrdersQuery, GetOrdersResult>
{
    public async Task<GetOrdersResult> Handle(GetOrdersQuery query, CancellationToken cancellationToken)
    {
        // 1. Extract pagination parameters
        var pageIndex = query.PaginationRequest.PageIndex;
        var pageSize = query.PaginationRequest.PageSize;

        // 2. Get total count for the UI/Client to calculate total pages
        var totalCount = await dbContext.Orders.LongCountAsync(cancellationToken);

        // 3. Retrieve paginated list
        var orders = await dbContext.Orders
                       .Include(o => o.OrderItems)
                       .AsNoTracking() // Performance optimization for read-only query
                       .OrderBy(o => o.OrderName.Value)
                       .Skip(pageSize * pageIndex)
                       .Take(pageSize)
                       .ToListAsync(cancellationToken);

        // 4. Wrap in PaginatedResult and return
        return new GetOrdersResult(
            new PaginatedResult<OrderDto>(
                pageIndex,
                pageSize,
                totalCount,
                orders.ToOrderDtoList()));
    }
}