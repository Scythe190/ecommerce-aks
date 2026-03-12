using Microsoft.EntityFrameworkCore;
using EShop.PaymentApi.Data;
using EShop.Contracts.DTOs;

namespace EShop.PaymentApi.Endpoints;

public static class PaymentEndpoints
{
    public static void MapPaymentEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/payments");

        group.MapGet("/{orderId:guid}", async (PaymentDbContext db, Guid orderId) =>
        {
            var payment = await db.Payments.FirstOrDefaultAsync(p => p.OrderId == orderId);
            if (payment is null) return Results.NotFound();
            return Results.Ok(new PaymentDto(payment.Id, payment.OrderId, payment.Amount, payment.Status.ToString(), payment.ProcessedAt));
        });
    }
}
