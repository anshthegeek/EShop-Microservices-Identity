using Ordering.Application.Data;
using Ordering.Application.Dtos;
using Ordering.Application.Orders.Commands.CreateOrder;
using Ordering.Domain.Models;
using Ordering.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using MediatR;

namespace Ordering.Application.Orders.Commands.CreateOrder;

public class CreateOrderHandler(IApplicationDbContext dbContext)
    : ICommandHandler<CreateOrderCommand, CreateOrderResult>
{
    public async Task<CreateOrderResult> Handle(CreateOrderCommand command, CancellationToken cancellationToken)
    {
        // 1. Validate and Retrieve/Create Customer
        // This ensures that 189dc8dc... always maps to one record
        var customerId = CustomerId.Of(command.Order.CustomerId);

        var customer = await dbContext.Customers
            .FirstOrDefaultAsync(c => c.Id == customerId, cancellationToken);

        if (customer == null)
        {
            // Create the customer only if they don't exist in the Ordering DB
            customer = Customer.Create(
                customerId,
                command.Order.OrderName, // The first name used becomes the permanent record
                command.Order.ShippingAddress.EmailAddress);

            dbContext.Customers.Add(customer);
        }
        else
        {
            // OPTIONAL: If you want to prevent a different "OrderName" from using the same ID
            // you could log a warning or force the OrderName to match the Customer name.
            // command.Order = command.Order with { OrderName = customer.Name.Value };
        }

        // 2. Create the Order entity
        // We pass the verified customer.Id to link them correctly
        var order = CreateNewOrder(command.Order, customer.Id);

        // 3. Persist to Database
        dbContext.Orders.Add(order);
        await dbContext.SaveChangesAsync(cancellationToken);

        // 4. Return the generated Order ID
        return new CreateOrderResult(order.Id.Value);
    }

    private Order CreateNewOrder(OrderDto orderDto, CustomerId verifiedCustomerId)
    {
        var shippingAddress = Address.Of(
            orderDto.ShippingAddress.FirstName,
            orderDto.ShippingAddress.LastName,
            orderDto.ShippingAddress.EmailAddress,
            orderDto.ShippingAddress.AddressLine,
            orderDto.ShippingAddress.Country,
            orderDto.ShippingAddress.State,
            orderDto.ShippingAddress.ZipCode);

        var billingAddress = Address.Of(
            orderDto.BillingAddress.FirstName,
            orderDto.BillingAddress.LastName,
            orderDto.BillingAddress.EmailAddress,
            orderDto.BillingAddress.AddressLine,
            orderDto.BillingAddress.Country,
            orderDto.BillingAddress.State,
            orderDto.BillingAddress.ZipCode);

        var newOrder = Order.Create(
                id: OrderId.Of(Guid.NewGuid()),
                customerId: verifiedCustomerId, // Using the ID from the database record
                orderName: OrderName.Of(orderDto.OrderName),
                shippingAddress: shippingAddress,
                billingAddress: billingAddress,
                payment: Payment.Of(
                    orderDto.Payment.CardName,
                    orderDto.Payment.CardNumber,
                    orderDto.Payment.Expiration,
                    orderDto.Payment.Cvv,
                    orderDto.Payment.PaymentMethod)
                );

        foreach (var orderItemDto in orderDto.OrderItems)
        {
            newOrder.Add(ProductId.Of(orderItemDto.ProductId), orderItemDto.Quantity, orderItemDto.Price);
        }

        return newOrder;
    }
}