using BuildingBlocks.Messaging.Events;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.CreateOrder;

namespace Ordering.Application.Orders.EventHandlers.Integration;

public class BasketCheckoutEventHandler
    (ISender sender, ILogger<BasketCheckoutEventHandler> logger)
    : IConsumer<BasketCheckoutEvent>
{
    public async Task Consume(ConsumeContext<BasketCheckoutEvent> context)
    {
        // 1. Log the incoming message for debugging
        logger.LogInformation("Integration Event handled: {IntegrationEvent} for User: {UserName}",
            context.Message.GetType().Name, context.Message.UserName);

        // 2. Map and Send
        try
        {
            var command = MapToCreateOrderCommand(context.Message);
            await sender.Send(command);
        }
        catch (Exception ex)
        {
            // This will catch the SaveChangesAsync failure shown in your logs
            logger.LogError(ex, "Error processing basket checkout for user: {UserName}", context.Message.UserName);
            throw; // Re-throw to allow MassTransit to move the message to the _error queue
        }
    }

    private CreateOrderCommand MapToCreateOrderCommand(BasketCheckoutEvent message)
    {
        var addressDto = new AddressDto(
            message.FirstName,
            message.LastName,
            message.EmailAddress,
            message.AddressLine,
            message.Country,
            message.State,
            message.ZipCode);

        var paymentDto = new PaymentDto(
            message.CardName,
            message.CardNumber,
            message.Expiration,
            message.CVV,
            message.PaymentMethod);

        var orderId = Guid.NewGuid();

        // 3. Normalize the OrderName (Lowercase) to match your Basket/Identity logic
        // This ensures your GET /orders/ name query actually finds the record
        var normalizedUserName = message.UserName.ToLowerInvariant();

        // 4. Map Items
        var orderItems = message.Items?.Select(item => new OrderItemDto(
            orderId,
            item.ProductId,
            item.Quantity,
            item.Price)).ToList() ?? new List<OrderItemDto>();

        var orderDto = new OrderDto(
            Id: orderId,
            CustomerId: message.CustomerId,
            OrderName: normalizedUserName, // Using lowercase name
            ShippingAddress: addressDto,
            BillingAddress: addressDto,
            Payment: paymentDto,
            Status: Ordering.Domain.Enums.OrderStatus.Pending,
            OrderItems: orderItems);

        return new CreateOrderCommand(orderDto);
    }
}