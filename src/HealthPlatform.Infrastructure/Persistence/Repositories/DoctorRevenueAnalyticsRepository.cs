using HealthPlatform.Application.DoctorDashboard;
using HealthPlatform.Domain.Payments;
using Microsoft.EntityFrameworkCore;

namespace HealthPlatform.Infrastructure.Persistence.Repositories;

public sealed class DoctorRevenueAnalyticsRepository(ApplicationDbContext db) : IDoctorRevenueAnalyticsRepository
{
    public async Task<DoctorRevenueAnalyticsReadModel> GetRevenueAnalyticsAsync(
        Guid doctorId,
        DateTime fromUtcInclusive,
        DateTime toUtcExclusive,
        CancellationToken ct)
    {
        var payments = await (
            from payment in db.Payments.AsNoTracking()
            join appointment in db.Appointments.AsNoTracking()
                on payment.AppointmentId equals appointment.Id
            where appointment.DoctorId == doctorId
                && payment.Status == PaymentStatus.Completed
                && payment.AppointmentId != null
                && payment.CompletedAtUtc != null
                && payment.CompletedAtUtc >= fromUtcInclusive
                && payment.CompletedAtUtc < toUtcExclusive
            select new DoctorRevenuePaymentReadModel(
                payment.CompletedAtUtc!.Value,
                payment.Currency,
                payment.AmountMinorUnits,
                appointment.ConsultationType))
            .ToListAsync(ct);

        return new DoctorRevenueAnalyticsReadModel(payments);
    }
}
