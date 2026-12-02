using System.Net;
using Vitalita.API.IntegrationTests.Infrastructure;

namespace Vitalita.API.IntegrationTests;

/// <summary>
///     Monitoring (TS05, US15-US18, US20): /medication-administrations, /medical-appointments, /medical-exams and
///     /care-activities with older adult ownership. Bodies have the shape the frontend sends (whole entity, with
///     <c>id</c> and <c>recordedByUserId</c>), which the API ignores.
/// </summary>
public sealed class MonitoringRecordsEndpointsTests(VitalitaApiFactory factory) : ApiTestBase(factory)
{
    private static string Now => DateTime.UtcNow.AddSeconds(-5).ToString("O");

    private static string InDays(int days) => DateTime.UtcNow.AddDays(days).ToString("O");

    private sealed record World(Caregiver Caregiver, int OlderAdultId, FamilyMember Family, Caregiver Outsider);

    private async Task<World> GivenWorldAsync()
    {
        var caregiver = await Given.CaregiverAsync("rec-caregiver");
        var olderAdultId = await Given.OlderAdultAsync(caregiver);
        var family = await Given.FamilyMemberWithAccessAsync(caregiver, olderAdultId);
        var outsider = await Given.CaregiverAsync("rec-outsider");
        return new World(caregiver, olderAdultId, family, outsider);
    }

    private async Task<int> MedicationAsync(World world) =>
        (await Api.PostAsync("/medications", new
        {
            olderAdultId = world.OlderAdultId, name = "Losartán", dosage = "50 mg",
            scheduleTimes = new[] { "08:00", "20:00" }
        }, world.Caregiver.Token)).ShouldBe(HttpStatusCode.Created).Id;

    private static object Dose(int olderAdultId, int medicationId, string scheduledTime = "08:00",
        string status = "Administered", string? administeredAt = null) => new
    {
        id = (int?)null, medicationId, olderAdultId, scheduledTime, administeredAt = administeredAt ?? Now,
        dosageGiven = "50 mg", status
    };

    private static object Appointment(int olderAdultId, string status = "Scheduled", string result = "") => new
    {
        olderAdultId, specialty = "Cardiología", doctorName = "Dr. Carlos Mendoza", location = "Clínica San Felipe",
        scheduledAt = InDays(7), status, result, observations = ""
    };

    private static object Exam(int olderAdultId, string status = "PendingResult", string resultSummary = "",
        string? performedAt = null) => new
    {
        olderAdultId, examType = "Hemograma completo", category = "Laboratory", performedAt = performedAt ?? Now,
        resultSummary, status
    };

    private static object Activity(int olderAdultId, string activityType = "Therapy", string? performedAt = null) => new
    {
        id = (int?)null, olderAdultId, recordedByUserId = 999, activityType,
        description = "Caminata de 20 minutos en el parque.", performedAt = performedAt ?? Now, completed = true
    };

    // Medication administrations

    [Fact]
    public async Task Dose_IsRecordedWithTheTokenAuthor_AndTheSameDoseTwiceIs409()
    {
        var world = await GivenWorldAsync();
        var medicationId = await MedicationAsync(world);
        var token = world.Caregiver.Token;

        var dose = (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, medicationId), token))
            .ShouldBe(HttpStatusCode.Created);
        Assert.Equal(medicationId, dose.Json.GetProperty("medicationId").GetInt32());
        Assert.Equal(world.Caregiver.Account.UserId, dose.Json.GetProperty("recordedByUserId").GetInt32());
        Assert.Equal("08:00", dose.Str("scheduledTime"));
        Assert.Equal("Administered", dose.Str("status"));
        Assert.EndsWith("Z", dose.Str("administeredAt"));
        Assert.EndsWith($"/api/v1/medication-administrations/{dose.Id}", dose.Location?.ToString());

        (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, medicationId), token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.DuplicateDose);
        (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, medicationId, "20:00"), token))
            .ShouldBe(HttpStatusCode.Created);

        var skipped = (await Api.PutAsync($"/medication-administrations/{dose.Id}",
            Dose(world.OlderAdultId, medicationId, status: "Skipped"), token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Skipped", skipped.Str("status"));

        var list = (await Api.GetAsync(
                $"/medication-administrations?olderAdultId={world.OlderAdultId}&medicationId={medicationId}",
                world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal(2, list.Items.Length);
    }

    [Fact]
    public async Task Dose_WithAMedicationOfAnotherOlderAdult_Returns400_AndAnInvalidTimeReturns400()
    {
        var world = await GivenWorldAsync();
        var otherOlderAdultId = await Given.OlderAdultAsync(world.Caregiver, "Rosa");
        var otherMedicationId = (await Api.PostAsync("/medications", new
        {
            olderAdultId = otherOlderAdultId, name = "Metformina", dosage = "850 mg", scheduleTimes = new[] { "08:00" }
        }, world.Caregiver.Token)).ShouldBe(HttpStatusCode.Created).Id;

        (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, otherMedicationId),
                world.Caregiver.Token))
            .ShouldBeValidationProblem("medicationId", Messages.MedicationOfOlderAdultNotFound);
        (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, otherMedicationId, "8:00"),
                world.Caregiver.Token))
            .ShouldBeValidationProblem("scheduledTime", Messages.ScheduledTimeFormat);
    }

    // Medical appointments

    [Fact]
    public async Task Appointment_IsRegistered_Completed_AndThenKeepsItsStatus()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;

        var appointment = (await Api.PostAsync("/medical-appointments", Appointment(world.OlderAdultId), token))
            .ShouldBe(HttpStatusCode.Created);
        Assert.Equal("Scheduled", appointment.Str("status"));
        Assert.Equal("Cardiología", appointment.Str("specialty"));
        Assert.EndsWith("Z", appointment.Str("scheduledAt"));

        var completed = (await Api.PutAsync($"/medical-appointments/{appointment.Id}", new
        {
            id = appointment.Id, olderAdultId = world.OlderAdultId, specialty = "Cardiología",
            doctorName = "Dr. Carlos Mendoza", location = "Clínica San Felipe", scheduledAt = InDays(7),
            status = "Completed", result = "Presión controlada.", observations = "Control en tres meses."
        }, token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Completed", completed.Str("status"));
        Assert.Equal("Control en tres meses.", completed.Str("observations"));

        (await Api.PutAsync($"/medical-appointments/{appointment.Id}", Appointment(world.OlderAdultId), token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.AppointmentStatusTransitionNotAllowed);

        var scheduled = (await Api.GetAsync(
                $"/medical-appointments?olderAdultId={world.OlderAdultId}&status=Scheduled", world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Empty(scheduled.Items);
    }

    // Medical exams

    [Fact]
    public async Task Exam_RequestedInTheFuture_IsAccepted_AndCompletedNeedsTheResult()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;

        var exam = (await Api.PostAsync("/medical-exams",
                Exam(world.OlderAdultId, "Requested", performedAt: InDays(10)), token))
            .ShouldBe(HttpStatusCode.Created);
        Assert.Equal("Requested", exam.Str("status"));
        Assert.Equal("Laboratory", exam.Str("category"));

        (await Api.PutAsync($"/medical-exams/{exam.Id}", Exam(world.OlderAdultId, "Completed"), token))
            .ShouldBeValidationProblem("resultSummary", Messages.ResultSummaryRequired);
        var completed = (await Api.PutAsync($"/medical-exams/{exam.Id}",
                Exam(world.OlderAdultId, "Completed", "Valores dentro del rango normal."), token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Completed", completed.Str("status"));
        (await Api.PutAsync($"/medical-exams/{exam.Id}", Exam(world.OlderAdultId), token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.ExamStatusTransitionNotAllowed);

        var filtered = (await Api.GetAsync(
                $"/medical-exams?olderAdultId={world.OlderAdultId}&category=Laboratory&status=Completed",
                world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal(exam.Id, Assert.Single(filtered.Items).GetProperty("id").GetInt32());
    }

    // Care activities

    [Fact]
    public async Task Activity_IgnoresTheClientAuthor_AndRejectsAFutureInstant()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;

        var activity = (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId), token))
            .ShouldBe(HttpStatusCode.Created);
        Assert.Equal(world.Caregiver.Account.UserId, activity.Json.GetProperty("recordedByUserId").GetInt32());
        Assert.Equal("Therapy", activity.Str("activityType"));
        Assert.True(activity.Json.GetProperty("completed").GetBoolean());

        (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId, performedAt: InDays(1)), token))
            .ShouldBeValidationProblem("performedAt", Messages.InstantInFuture);

        var updated = (await Api.PutAsync($"/care-activities/{activity.Id}",
            Activity(world.OlderAdultId, "Symptom"), token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Symptom", updated.Str("activityType"));

        var symptoms = (await Api.GetAsync($"/care-activities?olderAdultId={world.OlderAdultId}&activityType=Symptom",
            world.Family.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Single(symptoms.Items);
    }

    // Access rules

    [Fact]
    public async Task FamilyMember_ReadsButCannotWrite_AndOthersAreForbidden()
    {
        var world = await GivenWorldAsync();
        var medicationId = await MedicationAsync(world);
        var appointmentId = (await Api.PostAsync("/medical-appointments", Appointment(world.OlderAdultId),
            world.Caregiver.Token)).ShouldBe(HttpStatusCode.Created).Id;
        var family = world.Family.Token;
        var outsider = world.Outsider.Token;

        (await Api.GetAsync($"/medical-appointments/{appointmentId}", family)).ShouldBe(HttpStatusCode.OK);
        (await Api.PostAsync("/medication-administrations", Dose(world.OlderAdultId, medicationId), family))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
        (await Api.PutAsync($"/medical-appointments/{appointmentId}", Appointment(world.OlderAdultId, "Cancelled"),
                family))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
        (await Api.PostAsync("/medical-exams", Exam(world.OlderAdultId), family))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
        (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId), family))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);

        foreach (var path in new[]
                 {
                     "/medication-administrations", "/medical-appointments", "/medical-exams", "/care-activities"
                 })
        {
            (await Api.GetAsync($"{path}?olderAdultId={world.OlderAdultId}", outsider))
                .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
            (await Api.GetAsync($"{path}?olderAdultId={UnknownId}", world.Caregiver.Token))
                .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
            (await Api.GetAsync(path, world.Caregiver.Token))
                .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
        }

        (await Api.GetAsync($"/medical-appointments/{appointmentId}", outsider))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
        (await Api.GetAsync($"/medical-exams/{UnknownId}", world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.NotFound, Messages.MedicalExamNotFound);
        (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId), outsider))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.MonitoringAccessForbidden);
    }

    [Fact]
    public async Task InvalidEnumsAndMovingARecord_Return400And409()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;
        var otherOlderAdultId = await Given.OlderAdultAsync(world.Caregiver, "Rosa");

        (await Api.PostAsync("/medical-exams", new
        {
            olderAdultId = world.OlderAdultId, examType = "Rayos X", category = "Xray", performedAt = Now,
            status = "PendingResult"
        }, token)).ShouldBeValidationProblem("category", Messages.InvalidExamCategory);
        (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId, "Walk"), token))
            .ShouldBeValidationProblem("activityType", Messages.InvalidCareActivityType);

        var activityId = (await Api.PostAsync("/care-activities", Activity(world.OlderAdultId), token))
            .ShouldBe(HttpStatusCode.Created).Id;
        (await Api.PutAsync($"/care-activities/{activityId}", Activity(otherOlderAdultId), token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.MonitoringOlderAdultChangeNotAllowed);
    }
}
