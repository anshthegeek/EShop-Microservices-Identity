namespace Ordering.Application.Orders.Queries.GetOrdersByName;

public class GetOrdersByNameHandler(IApplicationDbContext dbContext)
    : IQueryHandler<GetOrdersByNameQuery, GetOrdersByNameResult>
{
    public async Task<GetOrdersByNameResult> Handle(GetOrdersByNameQuery query, CancellationToken cancellationToken)
    {
        // Fetch orders where the OrderName matches the name from the Token exactly
        var orders = await dbContext.Orders
                .Include(o => o.OrderItems)
                .AsNoTracking()
                .Where(o => o.OrderName.Value == query.Name) // Changed .Contains to == for security
                .OrderBy(o => o.OrderName.Value)
                .ToListAsync(cancellationToken);

        // Map the Domain Entities to DTOs using your extension method
        return new GetOrdersByNameResult(orders.ToOrderDtoList());
    }
}  