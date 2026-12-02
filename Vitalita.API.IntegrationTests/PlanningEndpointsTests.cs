using System.Net;
using Vitalita.API.IntegrationTests.Infrastructure;

namespace Vitalita.API.IntegrationTests;

/// <summary>
///     Planning (TS08, US24, US25, US34): /reminders and /notifications. Bodies have the shape the frontend sends (the
///     whole entity, with <c>id</c>, <c>userId</c>, <c>reviewedAt</c>, <c>createdAt</c> and <c>readAt</c>), which the
///     API ignores.
/// </summary>
public sealed class PlanningEndpointsTests(VitalitaApiFactory factory) : ApiTestBase(factory)
{
    private static string InHours(double hours) => DateTime.UtcNow.AddHours(hours).ToString("O");

    private sealed record World(Caregiver Caregiver, int OlderAdultId, FamilyMember Family, Caregiver Outsider);

    private async Task<World> GivenWorldAsync()
    {
        var caregiver = await Given.CaregiverAsync("plan-caregiver");
        var olderAdultId = await Given.OlderAdultAsync(caregiver);
        var family = await Given.FamilyMemberWithAccessAsync(caregiver, olderAdultId);
        var outsider = await Given.CaregiverAsync("plan-outsider");
        return new World(caregiver, olderAdultId, family, outsider);
    }

    private static object Reminder(int olderAdultId, string scheduledAt, string status = "Pending",
        string type = "Appointment", int? id = null) => new
    {
        id, olderAdultId, userId = 999, relatedRecordId = 3, type, message = "Cardiología",
        scheduledAt, status, reviewedAt = "2020-01-01T00:00:00Z"
    };

    private static object Notification(int recipientUserId, int olderAdultId) => new
    {
        recipientUserId, olderAdultId, type = "ExamUpdate", title = "Nuevo examen",
        message = "Se registró el examen Perfil lipídico.", status = "Read", createdAt = "2020-01-01T00:00:00Z",
        readAt = (string?)null
    };

    [Fact]
    public async Task Reminder_IsCreatedWithTheTokenUser_AndAPastDateIs400()
    {
        var world = await GivenWorldAsync();

        var reminder = (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(24)),
            world.Caregiver.Token)).ShouldBe(HttpStatusCode.Created);
        Assert.Equal(world.Caregiver.Account.UserId, reminder.Json.GetProperty("userId").GetInt32());
        Assert.Equal(3, reminder.Json.GetProperty("relatedRecordId").GetInt32());
        Assert.Equal("Pending", reminder.Str("status"));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, reminder.Json.GetProperty("reviewedAt").ValueKind);
        Assert.EndsWith("Z", reminder.Str("scheduledAt"));
        Assert.EndsWith($"/api/v1/reminders/{reminder.Id}", reminder.Location?.ToString());

        (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(-24)), world.Caregiver.Token))
            .ShouldBeValidationProblem("scheduledAt", Messages.ReminderScheduledAtInPast);
    }

    [Fact]
    public async Task OverdueReminder_IsReviewedAndCancelled_SendingBackTheInstantItReceived()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;
        // Within the 5 minutes of tolerance, so it is created already overdue (the frontend sends "now").
        var first = (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(-0.05)), token))
            .ShouldBe(HttpStatusCode.Created);
        var second = (await Api.PostAsync("/reminders",
            Reminder(world.OlderAdultId, InHours(-0.05), "Sent", "ExamResult"), token)).ShouldBe(HttpStatusCode.Created);

        var reviewed = (await Api.PutAsync($"/reminders/{first.Id}",
            Reminder(world.OlderAdultId, first.Str("scheduledAt"), "Reviewed", id: first.Id), token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Reviewed", reviewed.Str("status"));
        var reviewedAt = DateTime.Parse(reviewed.Str("reviewedAt")).ToUniversalTime();
        Assert.True(reviewedAt > DateTime.UtcNow.AddMinutes(-5), "reviewedAt is set by the server");

        var cancelled = (await Api.PutAsync($"/reminders/{second.Id}",
            Reminder(world.OlderAdultId, second.Str("scheduledAt"), "Cancelled", "ExamResult", second.Id), token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Cancelled", cancelled.Str("status"));

        (await Api.PutAsync($"/reminders/{second.Id}",
                Reminder(world.OlderAdultId, second.Str("scheduledAt"), "Pending", "ExamResult"), token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.ReminderStatusTransitionNotAllowed);
        (await Api.PutAsync($"/reminders/{first.Id}",
                Reminder(world.OlderAdultId, InHours(-48), "Reviewed"), token))
            .ShouldBeValidationProblem("scheduledAt", Messages.ReminderScheduledAtInPast);
    }

    [Fact]
    public async Task Reminders_FamilyReads_OthersAreForbidden_AndFiltersWork()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;
        var appointment = (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(24)), token))
            .ShouldBe(HttpStatusCode.Created).Id;
        (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(48), type: "Other"), token))
            .ShouldBe(HttpStatusCode.Created);

        var all = (await Api.GetAsync($"/reminders?olderAdultId={world.OlderAdultId}", world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal(2, all.Items.Length);
        var filtered = (await Api.GetAsync($"/reminders?olderAdultId={world.OlderAdultId}&type=Appointment&status=Pending",
            world.Family.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal(appointment, Assert.Single(filtered.Items).GetProperty("id").GetInt32());

        (await Api.PostAsync("/reminders", Reminder(world.OlderAdultId, InHours(24)), world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.PlanningAccessForbidden);
        (await Api.GetAsync($"/reminders?olderAdultId={world.OlderAdultId}", world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.PlanningAccessForbidden);
        (await Api.GetAsync($"/reminders/{appointment}", world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.PlanningAccessForbidden);
        (await Api.GetAsync("/reminders", token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.PlanningAccessForbidden);
        (await Api.GetAsync($"/reminders/{UnknownId}", token))
            .ShouldBeProblem(HttpStatusCode.NotFound, Messages.ReminderNotFound);
    }

    [Fact]
    public async Task Notification_IsSentToTheFamily_ReadOnlyByThem_AndMarkedReadByTheServer()
    {
        var world = await GivenWorldAsync();
        var familyUserId = world.Family.Account.UserId;

        var notification = (await Api.PostAsync("/notifications", Notification(familyUserId, world.OlderAdultId),
            world.Caregiver.Token)).ShouldBe(HttpStatusCode.Created);
        Assert.Equal("Sent", notification.Str("status"));
        Assert.Equal(System.Text.Json.JsonValueKind.Null, notification.Json.GetProperty("readAt").ValueKind);
        Assert.True(DateTime.Parse(notification.Str("createdAt")).ToUniversalTime() > DateTime.UtcNow.AddMinutes(-5));

        var mine = (await Api.GetAsync($"/notifications?recipientUserId={familyUserId}", world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal(notification.Id, Assert.Single(mine.Items).GetProperty("id").GetInt32());
        (await Api.GetAsync($"/notifications?recipientUserId={familyUserId}", world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.NotificationAccessForbidden);
        (await Api.PutAsync($"/notifications/{notification.Id}", new { status = "Read" }, world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.NotificationAccessForbidden);

        // The frontend sends the whole notification with its own readAt; the server sets it.
        var read = (await Api.PutAsync($"/notifications/{notification.Id}", new
        {
            id = notification.Id, recipientUserId = familyUserId, olderAdultId = world.OlderAdultId,
            type = "ExamUpdate", title = "Otro título", message = "Otro mensaje", status = "Read",
            createdAt = "2020-01-01T00:00:00Z", readAt = "2020-01-01T00:00:00Z"
        }, world.Family.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Read", read.Str("status"));
        Assert.Equal("Nuevo examen", read.Str("title"));
        Assert.True(DateTime.Parse(read.Str("readAt")).ToUniversalTime() > DateTime.UtcNow.AddMinutes(-5));

        (await Api.PutAsync($"/notifications/{notification.Id}", new { status = "Sent" }, world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.NotificationStatusChangeNotAllowed);
        var unread = (await Api.GetAsync($"/notifications?recipientUserId={familyUserId}&status=Sent",
            world.Family.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Empty(unread.Items);
    }

    [Fact]
    public async Task Notification_ToAUserWithoutAccess_Is400_AndOnlyTheCaregiverInChargeSendsThem()
    {
        var world = await GivenWorldAsync();

        (await Api.PostAsync("/notifications", Notification(world.Outsider.Account.UserId, world.OlderAdultId),
                world.Caregiver.Token))
            .ShouldBeValidationProblem("recipientUserId", Messages.NotificationRecipientWithoutAccess);
        (await Api.PostAsync("/notifications", Notification(world.Family.Account.UserId, world.OlderAdultId),
                world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.NotificationAccessForbidden);
        (await Api.PostAsync("/notifications", Notification(world.Caregiver.Account.UserId, world.OlderAdultId),
                world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.NotificationAccessForbidden);
        (await Api.GetAsync("/notifications", world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.NotificationAccessForbidden);
    }
}
