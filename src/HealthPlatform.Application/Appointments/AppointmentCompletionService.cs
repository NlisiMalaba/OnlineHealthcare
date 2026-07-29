using HealthPlatform.Application.Outbox;
using HealthPlatform.Domain.Appointments;

namespace HealthPlatform.Application.Appointments;

public sealed class AppointmentCompletionService(
    IAppointmentRepository appointmentRepository,
    IOutboxRepository outboxRepository,
    IDomainEventPublisher domainEventPublisher)
    : IAppointmentCompletionService
{
    public async Task<bool> TryCompleteAsync(Guid appointmentId, DateTime completedAtUtc, CancellationToken ct)
    {
        var appointment = await appointmentRepository.GetByIdAsync(appointmentId, ct);
        if (appointment is null)
        {
            return false;
        }

        if (!appointment.TryMarkComplete(completedAtUtc))
        {
            return false;
        }

        await appointmentRepository.UpdateAsync(appointment, ct);

        var pendingEvents = appointment.DomainEvents.ToList();
        foreach (var domainEvent in pendingEvents)
        {
            await outboxRepository.EnqueueAsync(domainEvent, ct);
            await domainEventPublisher.PublishAsync(domainEvent, ct);
        }

        appointment.ClearDomainEvents();
        return true;
    }
}
