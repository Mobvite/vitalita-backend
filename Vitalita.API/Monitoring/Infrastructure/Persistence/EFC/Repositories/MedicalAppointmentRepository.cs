using Microsoft.EntityFrameworkCore;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace Vitalita.API.Monitoring.Infrastructure.Persistence.EFC.Repositories;

/// <summary>
///     EF Core repository for the <see cref="MedicalAppointment" /> aggregate.
/// </summary>
/// <param name="context">The EF Core database context.</param>
public class MedicalAppointmentRepository(AppDbContext context)
    : BaseRepository<MedicalAppointment>(context), IMedicalAppointmentRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicalAppointment>> FindByOlderAdultIdAsync(int olderAdultId,
        AppointmentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(status)
            .Where(appointment => appointment.OlderAdultId == olderAdultId)
            .OrderBy(appointment => appointment.Id)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<MedicalAppointment>> FindAllAsync(AppointmentStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        return await Filtered(status).OrderBy(appointment => appointment.Id).ToListAsync(cancellationToken);
    }

    private IQueryable<MedicalAppointment> Filtered(AppointmentStatus? status)
    {
        var records = Context.Set<MedicalAppointment>().AsQueryable();
        if (status is { } statusValue) records = records.Where(appointment => appointment.Status == statusValue);
        return records;
    }
}
