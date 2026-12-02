using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Exceptions;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Planning.Fakes;

namespace Vitalita.API.Tests.Planning.Domain.Model.Aggregates;

/// <summary>
///     Rules of the reminder and notification aggregates.
/// </summary>
public class PlanningAggregatesTests
{
    private static readonly DateTime Now = PlanningWorld.Now;

    // Reminders

    [Fact]
    public void Reminder_KeepsTheAuthor_AndTrimsTheMessage()
    {
        var reminder = new Reminder(1, 5, PlanningWorld.Reminder(), Now);

        Assert.Equal(5, reminder.UserId);
        Assert.Equal("Cita de Cardiología", reminder.Message);
        Assert.Equal(7, reminder.RelatedRecordId);
        Assert.Null(reminder.ReviewedAt);
    }

    [Fact]
    public void Reminder_InThePast_IsRejected_ButFiveMinutesOfSkewAreAccepted()
    {
        Assert.Throws<ScheduledAtInPastException>(() =>
            new Reminder(1, 5, PlanningWorld.Reminder(Now.AddMinutes(-10)), Now));

        var almostNow = new Reminder(1, 5, PlanningWorld.Reminder(Now.AddMinutes(-4)), Now);
        Assert.Equal(Now.AddMinutes(-4), almostNow.ScheduledAt);
    }

    [Theory]
    [InlineData(ReminderStatus.Reviewed)]
    [InlineData(ReminderStatus.Cancelled)]
    public void Reminder_CreatedInAFinalStatus_IsRejected(ReminderStatus status)
    {
        Assert.Throws<InvalidNewReminderStatusException>(() =>
            new Reminder(1, 5, PlanningWorld.Reminder(status: status), Now));
    }

    [Fact]
    public void Reminder_Overdue_CanBeReviewed_WithTheSameInstantWithinOneSecond()
    {
        var reminder = new Reminder(1, 5, PlanningWorld.Reminder(Now.AddHours(1)), Now);
        var later = Now.AddDays(2);

        // The client sends back the instant it received (here 500 ms off after a round trip).
        reminder.Update(1, PlanningWorld.Reminder(Now.AddHours(1).AddMilliseconds(500), ReminderStatus.Reviewed),
            later);

        Assert.Equal(ReminderStatus.Reviewed, reminder.Status);
        Assert.Equal(later, reminder.ReviewedAt);
        Assert.Equal(Now.AddHours(1), reminder.ScheduledAt);
    }

    [Theory]
    [InlineData(ReminderStatus.Pending)]
    [InlineData(ReminderStatus.Sent)]
    public void Reminder_PendingOrSent_CanBeCancelledWhenOverdue(ReminderStatus status)
    {
        var reminder = new Reminder(1, 5, PlanningWorld.Reminder(Now.AddHours(1), status), Now);

        reminder.Update(1, PlanningWorld.Reminder(Now.AddHours(1), ReminderStatus.Cancelled), Now.AddDays(3));

        Assert.Equal(ReminderStatus.Cancelled, reminder.Status);
        Assert.Null(reminder.ReviewedAt);
    }

    [Fact]
    public void Reminder_RescheduledToThePast_IsRejected_AndFinalStatusesDoNotChange()
    {
        var reminder = new Reminder(1, 5, PlanningWorld.Reminder(), Now);

        Assert.Throws<ScheduledAtInPastException>(() =>
            reminder.Update(1, PlanningWorld.Reminder(Now.AddHours(-2)), Now));
        Assert.Throws<OlderAdultChangeNotAllowedException>(() => reminder.Update(2, PlanningWorld.Reminder(), Now));

        reminder.Update(1, PlanningWorld.Reminder(status: ReminderStatus.Reviewed), Now);
        var reviewedAt = reminder.ReviewedAt;
        reminder.Update(1, PlanningWorld.Reminder(status: ReminderStatus.Reviewed), Now.AddHours(1));
        Assert.Equal(reviewedAt, reminder.ReviewedAt);
        Assert.Throws<ReminderStatusTransitionNotAllowedException>(() =>
            reminder.Update(1, PlanningWorld.Reminder(status: ReminderStatus.Pending), Now));
        Assert.Throws<ReminderStatusTransitionNotAllowedException>(() =>
            reminder.Update(1, PlanningWorld.Reminder(status: ReminderStatus.Cancelled), Now));
    }

    // Notifications

    [Fact]
    public void Notification_IsSent_WithTheServerInstant()
    {
        var notification = new Notification(10, 1, NotificationType.ExamUpdate, " Nuevo examen ", " Detalle ", Now);

        Assert.Equal(NotificationStatus.Sent, notification.Status);
        Assert.Equal(Now, notification.CreatedAt);
        Assert.Equal("Nuevo examen", notification.Title);
        Assert.Null(notification.ReadAt);
    }

    [Fact]
    public void Notification_CanOnlyBeMarkedAsRead()
    {
        var notification = new Notification(10, 1, NotificationType.ExamUpdate, "Nuevo examen", "Detalle", Now);

        notification.ChangeStatus(NotificationStatus.Sent, Now);
        Assert.Null(notification.ReadAt);
        Assert.Throws<NotificationStatusChangeNotAllowedException>(() =>
            notification.ChangeStatus(NotificationStatus.Failed, Now));

        notification.ChangeStatus(NotificationStatus.Read, Now.AddMinutes(5));
        notification.ChangeStatus(NotificationStatus.Read, Now.AddMinutes(9));
        Assert.Equal(Now.AddMinutes(5), notification.ReadAt);
        Assert.Throws<NotificationStatusChangeNotAllowedException>(() =>
            notification.ChangeStatus(NotificationStatus.Sent, Now));
    }
}
