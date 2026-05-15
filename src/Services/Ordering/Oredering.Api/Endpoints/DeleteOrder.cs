using Ordering.Application.Orders.Commands.DeleteOrder;

namespace Ordering.Api.Endpoints; // Fixed the namespace typo

//- Accepts the order ID as a parameter.
//- Constructs a DeleteOrderCommand.
//- Sends the command using MediatR (ISender).
//- Returns a success or not found response.

public record DeleteOrderResponse(bool IsSuccess);

public class DeleteOrder : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // Using {id:guid} ensures the route only matches if the ID is a valid GUID format
        app.MapDelete("/orders/{id:guid}", async (Guid id, ISender sender) =>
        {
            // Send the ID directly to the Command
            var result = await sender.Send(new DeleteOrderCommand(id));

            // Map the result to our API response
            var response = result.Adapt<DeleteOrderResponse>();

            return Results.Ok(response);
        })
        .WithName("DeleteOrder")
        .Produces<DeleteOrderResponse>(StatusCodes.Status200OK)
        .ProducesProblem(StatusCodes.Status400BadRequest)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .WithSummary("Delete Order")
        .WithDescription("Deletes an existing order and its associated items from the database.")
        .RequireAuthorization(); // Ensures only authenticated users (like Tiger) can delete
    }
}