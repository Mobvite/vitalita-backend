using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Monitoring.Fakes;

namespace Vitalita.API.Tests.Monitoring.Application.Internal.CommandServices;

/// <summary>
///     Command services of medication administrations, medical appointments, medical exams and care activities.
/// </summary>
public class MonitoringRecordsCommandServicesTests
{
    private static readonly DateTime Now = MonitoringWorld.Now;
    private readonly MonitoringWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    private async Task<int> MedicationAsync(int olderAdultId = MonitoringWorld.OlderAdult)
    {
        var medication = new Medication(olderAdultId, MonitoringWorld.MedicationData(true, "08:00", "12:00"));
        await _world.Medications.AddAsync(medication);
        return medication.Id;
    }

    private static CreateMedicationAdministrationCommand Dose(Requester requester, int medicationId,
        string time = "12:00", DateTime? at = null, int olderAdultId = MonitoringWorld.OlderAdult) =>
        new(requester, olderAdultId, medicationId, MonitoringWorld.Dose(time, at));

    // Medication administrations

    [Fact]
    public async Task CreateDose_ByCaregiverInCharge_UsesTheRequesterAsAuthor()
    {
        var medicationId = await MedicationAsync();

        var dose = SuccessOf(await _world.AdministrationCommands().Handle(Dose(MonitoringWorld.Caregiver, medicationId)));

        Assert.Equal(MonitoringWorld.Caregiver.UserId, dose.RecordedByUserId);
        Assert.Single(_world.Administrations.All);
        Assert.Equal(1, _world.UnitOfWork.CompleteCalls);
    }

    [Fact]
    public async Task CreateDose_PermissionRules()
    {
        var medicationId = await MedicationAsync();
        var service = _world.AdministrationCommands();

        Assert.Equal(MedicationAdministrationCommandError.Forbidden,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Family, medicationId))));
        Assert.Equal(MedicationAdministrationCommandError.Forbidden,
            FailureOf(await service.Handle(Dose(MonitoringWorld.OtherCaregiver, medicationId))));
        Assert.Equal(MedicationAdministrationCommandError.OlderAdultNotFound,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Admin, medicationId, olderAdultId: 999))));
        Assert.Empty(_world.Administrations.All);
    }

    [Fact]
    public async Task CreateDose_WithAMedicationOfAnotherOlderAdultOrUnknown_IsRejected()
    {
        var otherMedicationId = await MedicationAsync(MonitoringWorld.OtherOlderAdult);
        var service = _world.AdministrationCommands();

        Assert.Equal(MedicationAdministrationCommandError.MedicationNotFound,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Caregiver, otherMedicationId))));
        Assert.Equal(MedicationAdministrationCommandError.MedicationNotFound,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Caregiver, 999))));
    }

    [Fact]
    public async Task CreateDose_SameMedicationTimeAndPeruDay_IsADuplicate()
    {
        var medicationId = await MedicationAsync();
        var service = _world.AdministrationCommands();
        SuccessOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId)));

        Assert.Equal(MedicationAdministrationCommandError.DuplicateDose,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, at: Now.AddMinutes(-30)))));
        SuccessOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, "08:00")));
        SuccessOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, at: Now.AddDays(-1))));
        Assert.Equal(3, _world.Administrations.All.Count);
    }

    [Fact]
    public async Task CreateDose_InvalidTimeOrFutureInstant_IsRejected()
    {
        var medicationId = await MedicationAsync();
        var service = _world.AdministrationCommands();

        Assert.Equal(MedicationAdministrationCommandError.InvalidScheduledTime,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, "25:00"))));
        Assert.Equal(MedicationAdministrationCommandError.InstantInFuture,
            FailureOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, at: Now.AddHours(1)))));
    }

    [Fact]
    public async Task UpdateDose_Rules()
    {
        var medicationId = await MedicationAsync();
        var service = _world.AdministrationCommands();
        var first = SuccessOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId)));
        var second = SuccessOf(await service.Handle(Dose(MonitoringWorld.Caregiver, medicationId, "08:00")));
        UpdateMedicationAdministrationCommand Update(Requester requester, int id, string time = "08:00",
            int olderAdultId = MonitoringWorld.OlderAdult, int? medication = null,
            AdministrationStatus status = AdministrationStatus.Skipped) =>
            new(id, requester, olderAdultId, medication ?? medicationId, MonitoringWorld.Dose(time, Now, status));

        Assert.Equal(MedicationAdministrationCommandError.NotFound,
            FailureOf(await service.Handle(Update(MonitoringWorld.Caregiver, 99))));
        Assert.Equal(MedicationAdministrationCommandError.Forbidden,
            FailureOf(await service.Handle(Update(MonitoringWorld.Family, second.Id))));
        Assert.Equal(MedicationAdministrationCommandError.OlderAdultChangeNotAllowed,
            FailureOf(await service.Handle(Update(MonitoringWorld.Caregiver, second.Id,
                olderAdultId: MonitoringWorld.OtherOlderAdult))));
        Assert.Equal(MedicationAdministrationCommandError.MedicationChangeNotAllowed,
            FailureOf(await service.Handle(Update(MonitoringWorld.Caregiver, second.Id, medication: 999))));
        Assert.Equal(MedicationAdministrationCommandError.DuplicateDose,
            FailureOf(await service.Handle(Update(MonitoringWorld.Caregiver, second.Id, "12:00"))));

        var updated = SuccessOf(await service.Handle(Update(MonitoringWorld.Caregiver, second.Id)));
        Assert.Equal(AdministrationStatus.Skipped, updated.Status);
        Assert.NotEqual(first.Id, updated.Id);
    }

    // Medical appointments

    [Fact]
    public async Task Appointment_CreateAndComplete_ByCaregiver_NotByFamily()
    {
        var service = _world.AppointmentCommands();
        var appointment = SuccessOf(await service.Handle(new CreateMedicalAppointmentCommand(MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Appointment())));

        Assert.Equal(MedicalAppointmentCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateMedicalAppointmentCommand(MonitoringWorld.Family, MonitoringWorld.OlderAdult,
                MonitoringWorld.Appointment()))));
        Assert.Equal(MedicalAppointmentCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateMedicalAppointmentCommand(appointment.Id, MonitoringWorld.Family, MonitoringWorld.OlderAdult,
                MonitoringWorld.Appointment(AppointmentStatus.Completed)))));

        var completed = SuccessOf(await service.Handle(new UpdateMedicalAppointmentCommand(appointment.Id,
            MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
            MonitoringWorld.Appointment(AppointmentStatus.Completed, "Presión controlada."))));
        Assert.Equal(AppointmentStatus.Completed, completed.Status);
        Assert.Equal("Presión controlada.", completed.Result);
    }

    [Fact]
    public async Task Appointment_UpdateRules()
    {
        var service = _world.AppointmentCommands();
        var appointment = SuccessOf(await service.Handle(new CreateMedicalAppointmentCommand(MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Appointment(AppointmentStatus.Cancelled))));

        Assert.Equal(MedicalAppointmentCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateMedicalAppointmentCommand(99, MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Appointment()))));
        Assert.Equal(MedicalAppointmentCommandError.OlderAdultChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateMedicalAppointmentCommand(appointment.Id, MonitoringWorld.Caregiver,
                MonitoringWorld.OtherOlderAdult, MonitoringWorld.Appointment(AppointmentStatus.Cancelled)))));
        Assert.Equal(MedicalAppointmentCommandError.StatusTransitionNotAllowed, FailureOf(await service.Handle(
            new UpdateMedicalAppointmentCommand(appointment.Id, MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Appointment()))));
        Assert.Equal(MedicalAppointmentCommandError.OlderAdultNotFound, FailureOf(await service.Handle(
            new CreateMedicalAppointmentCommand(MonitoringWorld.Admin, 999, MonitoringWorld.Appointment()))));
    }

    // Medical exams

    [Fact]
    public async Task Exam_CompletedNeedsResult_AndIsFinal()
    {
        var service = _world.ExamCommands();

        Assert.Equal(MedicalExamCommandError.ResultSummaryRequired, FailureOf(await service.Handle(
            new CreateMedicalExamCommand(MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Exam(ExamStatus.Completed)))));
        var exam = SuccessOf(await service.Handle(new CreateMedicalExamCommand(MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Exam(ExamStatus.Requested, performedAt: Now.AddDays(5)))));

        Assert.Equal(MedicalExamCommandError.ResultSummaryRequired, FailureOf(await service.Handle(
            new UpdateMedicalExamCommand(exam.Id, MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Exam(ExamStatus.Completed)))));
        SuccessOf(await service.Handle(new UpdateMedicalExamCommand(exam.Id, MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Exam(ExamStatus.Completed, "Valores normales."))));
        Assert.Equal(MedicalExamCommandError.StatusTransitionNotAllowed, FailureOf(await service.Handle(
            new UpdateMedicalExamCommand(exam.Id, MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Exam()))));
        Assert.Equal(MedicalExamCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateMedicalExamCommand(exam.Id, MonitoringWorld.Family, MonitoringWorld.OlderAdult,
                MonitoringWorld.Exam(ExamStatus.Completed, "x")))));
        Assert.Equal(MedicalExamCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateMedicalExamCommand(MonitoringWorld.OtherCaregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Exam()))));
    }

    // Care activities

    [Fact]
    public async Task Activity_UsesTheRequesterAsAuthor_AndKeepsItOnUpdate()
    {
        var service = _world.ActivityCommands();
        var activity = SuccessOf(await service.Handle(new CreateCareActivityCommand(MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Activity())));

        var updated = SuccessOf(await service.Handle(new UpdateCareActivityCommand(activity.Id, MonitoringWorld.Admin,
            MonitoringWorld.OlderAdult, MonitoringWorld.Activity(CareActivityType.Feeding))));

        Assert.Equal(MonitoringWorld.Caregiver.UserId, updated.RecordedByUserId);
        Assert.Equal(CareActivityType.Feeding, updated.ActivityType);
    }

    [Fact]
    public async Task Activity_Rules()
    {
        var service = _world.ActivityCommands();

        Assert.Equal(CareActivityCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateCareActivityCommand(MonitoringWorld.Family, MonitoringWorld.OlderAdult,
                MonitoringWorld.Activity()))));
        Assert.Equal(CareActivityCommandError.InstantInFuture, FailureOf(await service.Handle(
            new CreateCareActivityCommand(MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Activity(at: Now.AddHours(1))))));
        var activity = SuccessOf(await service.Handle(new CreateCareActivityCommand(MonitoringWorld.Caregiver,
            MonitoringWorld.OlderAdult, MonitoringWorld.Activity())));
        Assert.Equal(CareActivityCommandError.OlderAdultChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateCareActivityCommand(activity.Id, MonitoringWorld.Caregiver, MonitoringWorld.OtherOlderAdult,
                MonitoringWorld.Activity()))));
        Assert.Equal(CareActivityCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateCareActivityCommand(99, MonitoringWorld.Caregiver, MonitoringWorld.OlderAdult,
                MonitoringWorld.Activity()))));
    }
}
