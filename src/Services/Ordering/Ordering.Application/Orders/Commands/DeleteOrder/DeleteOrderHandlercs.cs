namespace Ordering.Application.Orders.Commands.DeleteOrder;

public class DeleteOrderHandler(IApplicationDbContext dbContext)
    : ICommandHandler<DeleteOrderCommand, DeleteOrderResult>
{
    public async Task<DeleteOrderResult> Handle(DeleteOrderCommand command, CancellationToken cancellationToken)
    {
        // 1. Convert the Guid from the Command into the Domain-Specific OrderId
        var orderId = OrderId.Of(command.OrderId);

        // 2. Fetch the existing order from SQL Server
        // FindAsync is efficient here as it checks the tracker first
        var order = await dbContext.Orders
            .FindAsync([orderId], cancellationToken);

        if (order is null)
        {
            // Throwing this will trigger your Global Exception Handler to return a 404
            throw new OrderNotFoundException(command.OrderId);
        }

        // 3. Mark the Order for deletion
        // Note: Because of Cascade Delete in your DB configuration, 
        // this will automatically remove linked records in the OrderItems table.
        dbContext.Orders.Remove(order);

        // 4. Persist the changes to the database
        await dbContext.SaveChangesAsync(cancellationToken);

        // 5. Return success result
        return new DeleteOrderResult(true);
    } 
}      