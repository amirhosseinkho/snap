using Microsoft.EntityFrameworkCore;
using RideShare.Api.Domain.Entities;
using RideShare.Api.Domain.Enums;

namespace RideShare.Api.Application.Services;

public class PaymentService
{
    private readonly Infrastructure.Data.AppDbContext _db;
    public PaymentService(Infrastructure.Data.AppDbContext db)
    {
        _db = db;
    }

    public async Task<Payment> RecordPaymentAsync(Guid tripId, decimal amount, string currency, string method)
    {
        var payment = await _db.Payments.FirstOrDefaultAsync(p => p.TripId == tripId);
        if (payment == null)
        {
            payment = new Payment
            {
                PaymentId = Guid.NewGuid(),
                TripId = tripId,
                Amount = amount,
                Currency = currency,
                Method = method,
                Status = PaymentStatus.Paid,
                CreatedAt = DateTime.UtcNow
            };
            _db.Payments.Add(payment);
        }
        else
        {
            payment.Amount = amount; payment.Currency = currency; payment.Method = method; payment.Status = PaymentStatus.Paid;
        }
        await _db.SaveChangesAsync();
        return payment;
    }
}

