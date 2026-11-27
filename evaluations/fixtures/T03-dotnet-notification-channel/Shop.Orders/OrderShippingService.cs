using System.Globalization;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace Shop.Orders;

public sealed class OrderShippingService(ShopDbContext db, SmtpSettings smtpSettings, TimeProvider timeProvider)
{
    public async Task ShipAsync(int orderId, string trackingNumber, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(trackingNumber))
        {
            throw new ArgumentException("Tracking number is required.", nameof(trackingNumber));
        }

        var order = await db.Orders
            .Include(o => o.Customer)
            .Include(o => o.Lines)
            .SingleOrDefaultAsync(o => o.Id == orderId, cancellationToken);

        if (order is null)
        {
            throw new InvalidOperationException($"Order {orderId} was not found.");
        }

        if (order.Status == OrderStatus.Shipped)
        {
            throw new InvalidOperationException($"Order {orderId} has already been shipped.");
        }

        if (order.Status != OrderStatus.Paid)
        {
            throw new InvalidOperationException($"Order {orderId} cannot be shipped because it is {order.Status}.");
        }

        if (order.Lines.Count == 0)
        {
            throw new InvalidOperationException($"Order {orderId} has no lines.");
        }

        if (string.IsNullOrWhiteSpace(order.ShippingAddress))
        {
            throw new InvalidOperationException($"Order {orderId} has no shipping address.");
        }

        order.Status = OrderStatus.Shipped;
        order.TrackingNumber = trackingNumber.Trim();
        order.ShippedAt = timeProvider.GetUtcNow();
        await db.SaveChangesAsync(cancellationToken);

        var culture = CultureInfo.GetCultureInfo("en-US");
        var body = "Hello " + order.Customer.Name + ",\r\n\r\n";
        body = body + "Good news! Your order #" + order.Id + " is on its way.\r\n\r\n";
        body = body + "Items:\r\n";
        decimal total = 0;
        foreach (var line in order.Lines)
        {
            var lineTotal = line.Quantity * line.UnitPrice;
            total += lineTotal;
            body = body + " - " + line.Quantity + " x " + line.ProductName + ": " + lineTotal.ToString("C", culture) + "\r\n";
        }

        body = body + "\r\nTotal: " + total.ToString("C", culture) + "\r\n";
        body = body + "Shipping to: " + order.ShippingAddress + "\r\n";
        body = body + "Tracking number: " + order.TrackingNumber + "\r\n\r\n";
        body = body + "Thank you for shopping with us!\r\n";

        using var message = new MailMessage(smtpSettings.FromAddress, order.Customer.Email)
        {
            Subject = "Your order #" + order.Id + " has shipped",
            Body = body,
        };

        using var smtp = new SmtpClient(smtpSettings.Host, smtpSettings.Port)
        {
            EnableSsl = false,
            DeliveryMethod = SmtpDeliveryMethod.Network,
        };

        await smtp.SendMailAsync(message, cancellationToken);
    }
}
