using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Tests.Monitoring.Fakes;

namespace Vitalita.API.Tests.Monitoring.Application.Internal.QueryServices;

/// <summary>
///     Query services of medication administrations, medical appointments, medical exams and care activities.
/// </summary>
public class MonitoringRecordsQueryServicesTests
{
    private static readonly DateTime Now = MonitoringWorld.Now;
    private readonly MonitoringWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    [Fact]
    public async Task Administrations_ByOlderAdult_ForCaregiverAndFamily_WithMedicationFilter()
    {
        var first = new MedicationAdministration(MonitoringWorld.OlderAdult, 5, 1, MonitoringWorld.Dose(), Now);
        var second = new MedicationAdministration(MonitoringWorld.OlderAdult, 6, 1, MonitoringWorld.Dose(), Now);
        await _world.Administrations.AddAsync(first);
        await _world.Administrations.AddAsync(second);
        var service = _world.AdministrationQueries();

        Assert.Equal(2, SuccessOf(await service.Handle(new GetMedicationAdministrationsByOlderAdultIdQuery(
            MonitoringWorld.Family, MonitoringWorld.OlderAdult, null))).Count);
        Assert.Equal([second], SuccessOf(await service.Handle(new GetMedicationAdministrationsByOlderAdultIdQuery(
            MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult, 6))));
        Assert.Equal(MonitoringQueryError.Forbidden, FailureOf(await service.Handle(
            new GetMedicationAdministrationsByOlderAdultIdQuery(MonitoringWorld.Outsider, MonitoringWorld.OlderAdult,
                null))));
        Assert.Equal(MonitoringQueryError.Forbidden, FailureOf(await service.Handle(
            new GetAllMedicationAdministrationsQuery(MonitoringWorld.Caregiver, null))));
        Assert.Equal(2, SuccessOf(await service.Handle(
            new GetAllMedicationAdministrationsQuery(MonitoringWorld.Admin, null))).Count);
    }

    [Fact]
    public async Task Appointments_StatusFilter_AndById()
    {
        var scheduled = new MedicalAppointment(MonitoringWorld.OlderAdult, MonitoringWorld.Appointment());
        var cancelled = new MedicalAppointment(MonitoringWorld.OlderAdult,
            MonitoringWorld.Appointment(AppointmentStatus.Cancelled));
        await _world.Appointments.AddAsync(scheduled);
        await _world.Appointments.AddAsync(cancelled);
        var service = _world.AppointmentQueries();

        Assert.Equal([cancelled], SuccessOf(await service.Handle(new GetMedicalAppointmentsByOlderAdultIdQuery(
            MonitoringWorld.Family, MonitoringWorld.OlderAdult, AppointmentStatus.Cancelled))));
        Assert.Equal(scheduled, SuccessOf(await service.Handle(
            new GetMedicalAppointmentByIdQuery(MonitoringWorld.Family, scheduled.Id))));
        Assert.Equal(MonitoringQueryError.Forbidden, FailureOf(await service.Handle(
            new GetMedicalAppointmentByIdQuery(MonitoringWorld.OtherCaregiver, scheduled.Id))));
        Assert.Equal(MonitoringQueryError.NotFound, FailureOf(await service.Handle(
            new GetMedicalAppointmentByIdQuery(MonitoringWorld.Caregiver, 99))));
    }

    [Fact]
    public async Task Exams_CategoryAndStatusFilters()
    {
        var laboratory = new MedicalExam(MonitoringWorld.OlderAdult, MonitoringWorld.Exam());
        var imaging = new MedicalExam(MonitoringWorld.OlderAdult,
            MonitoringWorld.Exam(ExamStatus.Completed, "Sin hallazgos.") with { Category = ExamCategory.MedicalImaging });
        await _world.Exams.AddAsync(laboratory);
        await _world.Exams.AddAsync(imaging);
        var service = _world.ExamQueries();

        Assert.Equal([imaging], SuccessOf(await service.Handle(new GetMedicalExamsByOlderAdultIdQuery(
            MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult, ExamCategory.MedicalImaging, null))));
        Assert.Equal([laboratory], SuccessOf(await service.Handle(new GetMedicalExamsByOlderAdultIdQuery(
            MonitoringWorld.Family, MonitoringWorld.OlderAdult, null, ExamStatus.PendingResult))));
        Assert.Equal(MonitoringQueryError.Forbidden, FailureOf(await service.Handle(
            new GetMedicalExamsByOlderAdultIdQuery(MonitoringWorld.Caregiver, MonitoringWorld.OtherOlderAdult, null,
                null))));
    }

    [Fact]
    public async Task Activities_TypeFilter_AndAdminList()
    {
        var therapy = new CareActivity(MonitoringWorld.OlderAdult, 1, MonitoringWorld.Activity(), Now);
        var symptom = new CareActivity(MonitoringWorld.OlderAdult, 1,
            MonitoringWorld.Activity(CareActivityType.Symptom), Now);
        await _world.Activities.AddAsync(therapy);
        await _world.Activities.AddAsync(symptom);
        var service = _world.ActivityQueries();

        Assert.Equal([symptom], SuccessOf(await service.Handle(new GetCareActivitiesByOlderAdultIdQuery(
            MonitoringWorld.Family, MonitoringWorld.OlderAdult, CareActivityType.Symptom))));
        Assert.Equal([therapy], SuccessOf(await service.Handle(
            new GetAllCareActivitiesQuery(MonitoringWorld.Admin, CareActivityType.Therapy))));
        Assert.Equal(MonitoringQueryError.Forbidden, FailureOf(await service.Handle(
            new GetAllCareActivitiesQuery(MonitoringWorld.Family, null))));
    }
}
