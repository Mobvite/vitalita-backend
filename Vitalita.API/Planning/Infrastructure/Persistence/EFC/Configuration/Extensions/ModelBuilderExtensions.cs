using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitalita.API.Planning.Domain.Model.Aggregates;
using Vitalita.API.Planning.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Fluent API configuration of the Planning bounded context.
/// </summary>
/// <remarks>
///     Tables: <c>reminders</c> and <c>notifications</c>. <c>older_adult_id</c>, <c>user_id</c>,
///     <c>recipient_user_id</c> and <c>related_record_id</c> are stored by value only (no foreign keys, indexes only).
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Configures the Planning aggregates.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyPlanningConfiguration(this ModelBuilder builder)
    {
        ConfigureReminder(builder.Entity<Reminder>());
        ConfigureNotification(builder.Entity<Notification>());
    }

    private static void ConfigureReminder(EntityTypeBuilder<Reminder> entity)
    {
        entity.HasKey(reminder => reminder.Id);
        entity.Property(reminder => reminder.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(reminder => reminder.OlderAdultId).IsRequired();
        entity.HasIndex(reminder => reminder.OlderAdultId);
        entity.Property(reminder => reminder.UserId).IsRequired();
        entity.Property(reminder => reminder.RelatedRecordId);
        entity.Property(reminder => reminder.Type)
            .HasConversion<string>().HasMaxLength(PlanningLimits.EnumMaxLength).IsRequired();
        entity.Property(reminder => reminder.Message).HasMaxLength(PlanningLimits.MessageMaxLength).IsRequired();
        entity.Property(reminder => reminder.ScheduledAt).IsRequired();
        entity.Property(reminder => reminder.Status)
            .HasConversion<string>().HasMaxLength(PlanningLimits.EnumMaxLength).IsRequired();
        entity.Property(reminder => reminder.ReviewedAt);
    }

    private static void ConfigureNotification(EntityTypeBuilder<Notification> entity)
    {
        entity.HasKey(notification => notification.Id);
        entity.Property(notification => notification.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(notification => notification.RecipientUserId).IsRequired();
        entity.HasIndex(notification => notification.RecipientUserId);
        entity.Property(notification => notification.OlderAdultId).IsRequired();
        entity.Property(notification => notification.Type)
            .HasConversion<string>().HasMaxLength(PlanningLimits.EnumMaxLength).IsRequired();
        entity.Property(notification => notification.Title).HasMaxLength(PlanningLimits.TitleMaxLength).IsRequired();
        entity.Property(notification => notification.Message)
            .HasMaxLength(PlanningLimits.MessageMaxLength).IsRequired();
        entity.Property(notification => notification.Status)
            .HasConversion<string>().HasMaxLength(PlanningLimits.EnumMaxLength).IsRequired();
        entity.Property(notification => notification.ReadAt);
    }
}
