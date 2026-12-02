using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Exceptions;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Monitoring.Fakes;

namespace Vitalita.API.Tests.Monitoring.Domain.Model.Aggregates;

/// <summary>
///     Rules of the medication administration, medical appointment, medical exam and care activity aggregates.
/// </summary>
public class MonitoringRecordsTests
{
    private static readonly DateTime Now = MonitoringWorld.Now;

    // Medication administrations

    [Fact]
    public void Administration_KeepsTheDataAndTheAuthor()
    {
        var administration = new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose(" 08:00 "), Now);

        Assert.Equal("08:00", administration.ScheduledTime);
        Assert.Equal(5, administration.MedicationId);
        Assert.Equal(7, administration.RecordedByUserId);
        Assert.Equal(AdministrationStatus.Administered, administration.Status);
        Assert.Equal(DateTimeKind.Utc, administration.AdministeredAt.Kind);
    }

    [Theory]
    [InlineData("8:00")]
    [InlineData("24:00")]
    [InlineData("")]
    public void Administration_WithAnInvalidTime_Throws(string time)
    {
        Assert.Throws<InvalidScheduledTimeException>(() =>
            new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose(time), Now));
    }

    [Fact]
    public void Administration_InTheFuture_Throws()
    {
        Assert.Throws<InstantInFutureException>(() =>
            new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose(at: Now.AddHours(1)), Now));
    }

    [Fact]
    public void Administration_Update_KeepsOlderAdultAndMedication()
    {
        var administration = new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose(), Now);

        Assert.Throws<OlderAdultChangeNotAllowedException>(() =>
            administration.Update(2, 5, MonitoringWorld.Dose(), Now));
        Assert.Throws<MedicationChangeNotAllowedException>(() =>
            administration.Update(1, 6, MonitoringWorld.Dose(), Now));

        administration.Update(1, 5, MonitoringWorld.Dose(status: AdministrationStatus.Skipped), Now);
        Assert.Equal(AdministrationStatus.Skipped, administration.Status);
        Assert.Equal(7, administration.RecordedByUserId);
    }

    [Fact]
    public void Administration_SameDose_UsesThePeruDay()
    {
        // 04:00 UTC is still the previous day in Peru (23:00); 06:00 UTC is 01:00 of the same Peru day as noon.
        var lateNight = new MedicationAdministration(1, 5, 7,
            MonitoringWorld.Dose(at: new DateTime(2026, 11, 11, 4, 0, 0, DateTimeKind.Utc)), Now);
        var earlyMorning = new MedicationAdministration(1, 5, 7,
            MonitoringWorld.Dose(at: new DateTime(2026, 11, 11, 6, 0, 0, DateTimeKind.Utc)), Now);
        var noon = new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose(), Now);
        var otherTime = new MedicationAdministration(1, 5, 7, MonitoringWorld.Dose("20:00"), Now);

        Assert.True(earlyMorning.IsSameDoseAs(noon));
        Assert.False(lateNight.IsSameDoseAs(noon));
        Assert.False(otherTime.IsSameDoseAs(noon));
    }

    // Medical appointments

    [Fact]
    public void Appointment_TrimsText_AndAcceptsAFutureInstant()
    {
        var appointment = new MedicalAppointment(1, MonitoringWorld.Appointment());

        Assert.Equal("Cardiología", appointment.Specialty);
        Assert.Equal(Now.AddDays(7), appointment.ScheduledAt);
        Assert.Equal(AppointmentStatus.Scheduled, appointment.Status);
        Assert.Equal(string.Empty, appointment.Result);
    }

    [Fact]
    public void Appointment_Completed_KeepsItsStatus_ButItsResultCanBeCorrected()
    {
        var appointment = new MedicalAppointment(1, MonitoringWorld.Appointment());
        appointment.Update(1, MonitoringWorld.Appointment(AppointmentStatus.Completed, "Presión controlada."));

        appointment.Update(1, MonitoringWorld.Appointment(AppointmentStatus.Completed, "Presión estable."));
        Assert.Equal("Presión estable.", appointment.Result);

        Assert.Throws<StatusTransitionNotAllowedException>(() =>
            appointment.Update(1, MonitoringWorld.Appointment()));
        Assert.Throws<StatusTransitionNotAllowedException>(() =>
            appointment.Update(1, MonitoringWorld.Appointment(AppointmentStatus.Cancelled)));
    }

    [Fact]
    public void Appointment_Cancelled_IsFinal_AndTheOlderAdultNeverChanges()
    {
        var appointment = new MedicalAppointment(1, MonitoringWorld.Appointment());

        Assert.Throws<OlderAdultChangeNotAllowedException>(() => appointment.Update(2, MonitoringWorld.Appointment()));
        appointment.Update(1, MonitoringWorld.Appointment(AppointmentStatus.Cancelled));
        Assert.Throws<StatusTransitionNotAllowedException>(() =>
            appointment.Update(1, MonitoringWorld.Appointment(AppointmentStatus.Completed)));
    }

    // Medical exams

    [Fact]
    public void Exam_Requested_CanHaveAFutureDate()
    {
        var exam = new MedicalExam(1, MonitoringWorld.Exam(ExamStatus.Requested, performedAt: Now.AddDays(10)));

        Assert.Equal("Hemograma completo", exam.ExamType);
        Assert.Equal(Now.AddDays(10), exam.PerformedAt);
        Assert.Equal(string.Empty, exam.ResultSummary);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void Exam_CompletedWithoutResult_Throws(string? resultSummary)
    {
        Assert.Throws<ResultSummaryRequiredException>(() =>
            new MedicalExam(1, MonitoringWorld.Exam(ExamStatus.Completed, resultSummary)));
    }

    [Fact]
    public void Exam_Completed_DoesNotGoBackToPending()
    {
        var exam = new MedicalExam(1, MonitoringWorld.Exam());
        exam.Update(1, MonitoringWorld.Exam(ExamStatus.Requested));
        exam.Update(1, MonitoringWorld.Exam(ExamStatus.Completed, "Valores normales."));

        Assert.Equal(ExamStatus.Completed, exam.Status);
        Assert.Throws<StatusTransitionNotAllowedException>(() =>
            exam.Update(1, MonitoringWorld.Exam(ExamStatus.PendingResult)));
        Assert.Throws<OlderAdultChangeNotAllowedException>(() =>
            exam.Update(2, MonitoringWorld.Exam(ExamStatus.Completed, "Valores normales.")));
    }

    // Care activities

    [Fact]
    public void Activity_KeepsTheAuthor_AndRejectsTheFuture()
    {
        var activity = new CareActivity(1, 7, MonitoringWorld.Activity(), Now);

        Assert.Equal("Caminata de 20 minutos.", activity.Description);
        Assert.Equal(7, activity.RecordedByUserId);
        Assert.True(activity.Completed);
        Assert.Throws<InstantInFutureException>(() =>
            new CareActivity(1, 7, MonitoringWorld.Activity(at: Now.AddHours(1)), Now));

        activity.Update(1, MonitoringWorld.Activity(CareActivityType.Symptom), Now);
        Assert.Equal(CareActivityType.Symptom, activity.ActivityType);
        Assert.Equal(7, activity.RecordedByUserId);
        Assert.Throws<OlderAdultChangeNotAllowedException>(() =>
            activity.Update(2, MonitoringWorld.Activity(), Now));
    }
}
