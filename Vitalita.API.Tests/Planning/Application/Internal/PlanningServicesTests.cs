using Vitalita.API.Planning.Application.Errors;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.Commands;
using Vitalita.API.Planning.Domain.Model.Queries;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Tests.Planning.Fakes;

namespace Vitalita.API.Tests.Planning.Application.Internal;

/// <summary>
///     Command and query services of reminders and notifications.
/// </summary>
public class PlanningServicesTests
{
    private static readonly DateTime Now = PlanningWorld.Now;
    private readonly PlanningWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    private static CreateReminderCommand NewReminder(Requester requester, int olderAdultId = PlanningWorld.OlderAdult,
        DateTime? scheduledAt = null) =>
        new(requester, olderAdultId, PlanningWorld.Reminder(scheduledAt));

    private static CreateNotificationCommand NewNotification(Requester requester, int recipientUserId = 10,
        int olderAdultId = PlanningWorld.OlderAdult) =>
        new(requester, recipientUserId, olderAdultId, NotificationType.ExamUpdate, "Nuevo examen", "Detalle");

    // Reminders

    [Fact]
    public async Task CreateReminder_ByCaregiver_UsesTheRequesterAsUser()
    {
        var reminder = SuccessOf(await _world.ReminderCommands().Handle(NewReminder(PlanningWorld.Caregiver)));

        Assert.Equal(PlanningWorld.Caregiver.UserId, reminder.UserId);
        Assert.Equal(1, _world.UnitOfWork.CompleteCalls);
    }

    [Fact]
    public async Task CreateReminder_Rules()
    {
        var service = _world.ReminderCommands();

        Assert.Equal(ReminderCommandError.Forbidden, FailureOf(await service.Handle(NewReminder(PlanningWorld.Family))));
        Assert.Equal(ReminderCommandError.Forbidden,
            FailureOf(await service.Handle(NewReminder(PlanningWorld.OtherCaregiver))));
        Assert.Equal(ReminderCommandError.OlderAdultNotFound,
            FailureOf(await service.Handle(NewReminder(PlanningWorld.Admin, 999))));
        Assert.Equal(ReminderCommandError.ScheduledAtInPast,
            FailureOf(await service.Handle(NewReminder(PlanningWorld.Caregiver, scheduledAt: Now.AddDays(-1)))));
        Assert.Equal(ReminderCommandError.InvalidNewStatus, FailureOf(await service.Handle(
            new CreateReminderCommand(PlanningWorld.Caregiver, PlanningWorld.OlderAdult,
                PlanningWorld.Reminder(status: ReminderStatus.Reviewed)))));
        Assert.Empty(_world.Reminders.All);
    }

    [Fact]
    public async Task UpdateReminder_OverdueReviewAndCancel_AndRules()
    {
        var first = SuccessOf(await _world.ReminderCommands().Handle(NewReminder(PlanningWorld.Caregiver,
            scheduledAt: Now.AddHours(1))));
        var second = SuccessOf(await _world.ReminderCommands().Handle(NewReminder(PlanningWorld.Caregiver,
            scheduledAt: Now.AddHours(1))));
        _world.SetNow(Now.AddDays(5));
        var service = _world.ReminderCommands();
        UpdateReminderCommand Update(Requester requester, int id, ReminderStatus status,
            int olderAdultId = PlanningWorld.OlderAdult) =>
            new(id, requester, olderAdultId, PlanningWorld.Reminder(Now.AddHours(1), status));

        Assert.Equal(ReminderCommandError.NotFound,
            FailureOf(await service.Handle(Update(PlanningWorld.Caregiver, 99, ReminderStatus.Reviewed))));
        Assert.Equal(ReminderCommandError.Forbidden,
            FailureOf(await service.Handle(Update(PlanningWorld.Family, first.Id, ReminderStatus.Reviewed))));
        Assert.Equal(ReminderCommandError.OlderAdultChangeNotAllowed, FailureOf(await service.Handle(
            Update(PlanningWorld.Caregiver, first.Id, ReminderStatus.Reviewed, PlanningWorld.OtherOlderAdult))));

        var reviewed = SuccessOf(await service.Handle(Update(PlanningWorld.Caregiver, first.Id,
            ReminderStatus.Reviewed)));
        Assert.Equal(Now.AddDays(5), reviewed.ReviewedAt);
        var cancelled = SuccessOf(await service.Handle(Update(PlanningWorld.Caregiver, second.Id,
            ReminderStatus.Cancelled)));
        Assert.Equal(ReminderStatus.Cancelled, cancelled.Status);
        Assert.Equal(ReminderCommandError.StatusTransitionNotAllowed,
            FailureOf(await service.Handle(Update(PlanningWorld.Caregiver, second.Id, ReminderStatus.Pending))));
    }

    [Fact]
    public async Task ReminderQueries_ForCaregiverAndFamily_WithFilters_NotForOthers()
    {
        var appointment = new Reminder(PlanningWorld.OlderAdult, 1, PlanningWorld.Reminder(), Now);
        var personal = new Reminder(PlanningWorld.OlderAdult, 1,
            PlanningWorld.Reminder(type: ReminderType.Other, status: ReminderStatus.Sent), Now);
        await _world.Reminders.AddAsync(appointment);
        await _world.Reminders.AddAsync(personal);
        var service = _world.ReminderQueries();

        Assert.Equal(2, SuccessOf(await service.Handle(new GetRemindersByOlderAdultIdQuery(PlanningWorld.Family,
            PlanningWorld.OlderAdult, null, null))).Count);
        Assert.Equal([personal], SuccessOf(await service.Handle(new GetRemindersByOlderAdultIdQuery(
            PlanningWorld.Caregiver, PlanningWorld.OlderAdult, ReminderStatus.Sent, ReminderType.Other))));
        Assert.Equal(PlanningQueryError.Forbidden, FailureOf(await service.Handle(
            new GetRemindersByOlderAdultIdQuery(PlanningWorld.Outsider, PlanningWorld.OlderAdult, null, null))));
        Assert.Equal(PlanningQueryError.Forbidden,
            FailureOf(await service.Handle(new GetAllRemindersQuery(PlanningWorld.Caregiver, null, null))));
        Assert.Equal(PlanningQueryError.Forbidden, FailureOf(await service.Handle(
            new GetReminderByIdQuery(PlanningWorld.OtherCaregiver, appointment.Id))));
        Assert.Equal(PlanningQueryError.NotFound,
            FailureOf(await service.Handle(new GetReminderByIdQuery(PlanningWorld.Caregiver, 99))));
    }

    // Notifications

    [Fact]
    public async Task CreateNotification_ToFamilyOrCaregiver_NotToUsersWithoutAccess()
    {
        var service = _world.NotificationCommands();

        var toFamily = SuccessOf(await service.Handle(NewNotification(PlanningWorld.Caregiver)));
        Assert.Equal(NotificationStatus.Sent, toFamily.Status);
        Assert.Equal(Now, toFamily.CreatedAt);
        SuccessOf(await service.Handle(NewNotification(PlanningWorld.Caregiver, recipientUserId: 1)));

        Assert.Equal(NotificationCommandError.RecipientWithoutAccess,
            FailureOf(await service.Handle(NewNotification(PlanningWorld.Caregiver, recipientUserId: 3))));
        Assert.Equal(NotificationCommandError.Forbidden, FailureOf(await service.Handle(NewNotification(PlanningWorld.Family))));
        Assert.Equal(NotificationCommandError.Forbidden,
            FailureOf(await service.Handle(NewNotification(PlanningWorld.OtherCaregiver))));
        Assert.Equal(NotificationCommandError.OlderAdultNotFound,
            FailureOf(await service.Handle(NewNotification(PlanningWorld.Admin, olderAdultId: 999))));
        Assert.Equal(2, _world.Notifications.All.Count);
    }

    [Fact]
    public async Task UpdateNotification_OnlyTheRecipient_MarksItAsRead()
    {
        var notification = SuccessOf(await _world.NotificationCommands().Handle(NewNotification(PlanningWorld.Caregiver)));
        _world.SetNow(Now.AddMinutes(30));
        var service = _world.NotificationCommands();

        Assert.Equal(NotificationCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateNotificationStatusCommand(notification.Id, PlanningWorld.Caregiver, NotificationStatus.Read))));
        Assert.Equal(NotificationCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateNotificationStatusCommand(99, PlanningWorld.Family, NotificationStatus.Read))));
        Assert.Equal(NotificationCommandError.StatusChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateNotificationStatusCommand(notification.Id, PlanningWorld.Family, NotificationStatus.Failed))));

        var read = SuccessOf(await service.Handle(
            new UpdateNotificationStatusCommand(notification.Id, PlanningWorld.Family, NotificationStatus.Read)));
        Assert.Equal(NotificationStatus.Read, read.Status);
        Assert.Equal(Now.AddMinutes(30), read.ReadAt);
    }

    [Fact]
    public async Task NotificationQueries_AreForTheRecipientOnly()
    {
        var notification = new Notification(10, PlanningWorld.OlderAdult, NotificationType.HealthUpdate, "t", "m", Now);
        await _world.Notifications.AddAsync(notification);
        var service = _world.NotificationQueries();

        Assert.Equal([notification], SuccessOf(await service.Handle(
            new GetNotificationsByRecipientUserIdQuery(PlanningWorld.Family, 10, null))));
        Assert.Empty(SuccessOf(await service.Handle(
            new GetNotificationsByRecipientUserIdQuery(PlanningWorld.Family, 10, NotificationStatus.Read))));
        Assert.Equal(PlanningQueryError.Forbidden, FailureOf(await service.Handle(
            new GetNotificationsByRecipientUserIdQuery(PlanningWorld.Caregiver, 10, null))));
        Assert.Equal(PlanningQueryError.Forbidden,
            FailureOf(await service.Handle(new GetAllNotificationsQuery(PlanningWorld.Family, null))));
        Assert.Single(SuccessOf(await service.Handle(new GetAllNotificationsQuery(PlanningWorld.Admin, null))));
        Assert.Equal(PlanningQueryError.Forbidden,
            FailureOf(await service.Handle(new GetNotificationByIdQuery(PlanningWorld.Caregiver, notification.Id))));
        Assert.Equal(notification,
            SuccessOf(await service.Handle(new GetNotificationByIdQuery(PlanningWorld.Family, notification.Id))));
    }
}
