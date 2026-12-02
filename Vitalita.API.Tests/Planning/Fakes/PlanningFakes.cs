using Microsoft.Extensions.Logging.Abstractions;
using Vitalita.API.Planning.Application.Internal.CommandServices;
using Vitalita.API.Planning.Application.Internal.OutboundServices;
using Vitalita.API.Planning.Application.Internal.Policies;
using Vitalita.API.Planning.Application.Internal.QueryServices;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;
using Vitalita.API.Planning.Domain.Repositories;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Tests.IAM.Fakes;
using Vitalita.API.Tests.Profiles.Fakes;

namespace Vitalita.API.Tests.Planning.Fakes;

internal sealed class InMemoryReminderRepository : InMemoryRepository<Reminder>, IReminderRepository
{
    public Task<IReadOnlyList<Reminder>> FindByOlderAdultIdAsync(int olderAdultId, ReminderStatus? status = null,
        ReminderType? type = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Reminder>>(Items.Where(item => item.OlderAdultId == olderAdultId &&
            (status is null || item.Status == status) && (type is null || item.Type == type)).ToList());

    public Task<IReadOnlyList<Reminder>> FindAllAsync(ReminderStatus? status = null, ReminderType? type = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Reminder>>(Items.Where(item =>
            (status is null || item.Status == status) && (type is null || item.Type == type)).ToList());
}

internal sealed class InMemoryNotificationRepository : InMemoryRepository<Notification>, INotificationRepository
{
    public Task<IReadOnlyList<Notification>> FindByRecipientUserIdAsync(int recipientUserId,
        NotificationStatus? status = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Notification>>(Items.Where(item =>
            item.RecipientUserId == recipientUserId && (status is null || item.Status == status)).ToList());

    public Task<IReadOnlyList<Notification>> FindAllAsync(NotificationStatus? status = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Notification>>(Items.Where(item => status is null || item.Status == status)
            .ToList());
}

/// <summary>
///     Profiles answers for the Planning tests: which older adults exist, who manages them and who can read them.
/// </summary>
internal sealed class FakePlanningProfilesService : IExternalProfilesService
{
    private readonly HashSet<int> _olderAdults = [];
    private readonly HashSet<(int UserId, int OlderAdultId)> _managers = [];
    private readonly HashSet<(int UserId, int OlderAdultId)> _readers = [];

    public FakePlanningProfilesService WithOlderAdult(int olderAdultId, int caregiverUserId,
        params int[] familyUserIds)
    {
        _olderAdults.Add(olderAdultId);
        _managers.Add((caregiverUserId, olderAdultId));
        _readers.Add((caregiverUserId, olderAdultId));
        foreach (var familyUserId in familyUserIds) _readers.Add((familyUserId, olderAdultId));
        return this;
    }

    public Task<bool> ExistsOlderAdultAsync(int olderAdultId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_olderAdults.Contains(olderAdultId));

    public Task<bool> CanReadOlderAdultAsync(int userId, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_readers.Contains((userId, olderAdultId)));

    public Task<bool> CanManageOlderAdultAsync(int userId, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_managers.Contains((userId, olderAdultId)));
}

/// <summary>
///     Planning world in memory. Older adult 1 is managed by caregiver user 1 and followed by family user 10;
///     older adult 2 is managed by caregiver user 2. User 3 is a caregiver with no older adults.
/// </summary>
internal sealed class PlanningWorld
{
    public static readonly DateTime Now = new(2026, 11, 11, 15, 0, 0, DateTimeKind.Utc);

    public const int OlderAdult = 1;
    public const int OtherOlderAdult = 2;

    public InMemoryReminderRepository Reminders { get; } = new();
    public InMemoryNotificationRepository Notifications { get; } = new();
    public FakeUnitOfWork UnitOfWork { get; } = new();
    public FixedClock Clock { get; private set; } = new(Now);

    public FakePlanningProfilesService Profiles { get; } = new FakePlanningProfilesService()
        .WithOlderAdult(OlderAdult, 1, 10)
        .WithOlderAdult(OtherOlderAdult, 2);

    public PlanningAccessPolicy Policy => new(Profiles);

    public static Requester Caregiver => new(1, Requester.CaregiverRole, "c1@vitalita.test");
    public static Requester OtherCaregiver => new(2, Requester.CaregiverRole, "c2@vitalita.test");
    public static Requester Outsider => new(3, Requester.CaregiverRole, "c3@vitalita.test");
    public static Requester Family => new(10, Requester.FamilyMemberRole, "f10@vitalita.test");
    public static Requester Admin => new(99, Requester.AdminRole, "admin@vitalita.test");

    /// <summary>Moves the clock (for example to make a reminder overdue).</summary>
    public void SetNow(DateTime utcNow) => Clock = new FixedClock(utcNow);

    public ReminderCommandService ReminderCommands() =>
        new(Reminders, Policy, Clock, UnitOfWork, NullLogger<ReminderCommandService>.Instance);

    public NotificationCommandService NotificationCommands() =>
        new(Notifications, Policy, Clock, UnitOfWork, NullLogger<NotificationCommandService>.Instance);

    public ReminderQueryService ReminderQueries() => new(Reminders, Policy);

    public NotificationQueryService NotificationQueries() => new(Notifications);

    public static ReminderData Reminder(DateTime? scheduledAt = null, ReminderStatus status = ReminderStatus.Pending,
        ReminderType type = ReminderType.Appointment) =>
        new(7, type, " Cita de Cardiología ", scheduledAt ?? Now.AddDays(1), status);
}
