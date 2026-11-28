using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Fluent API configuration of the Subscriptions bounded context.
/// </summary>
/// <remarks>
///     Tables: <c>plans</c> (seeded with the catalog), <c>subscriptions</c> and <c>payments</c>. <c>user_id</c>
///     references IAM by value only (no foreign key, index only). Payments reference their subscription with a
///     foreign key inside the context.
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     The plan catalog, the same five plans used by the frontend mock (<c>server/db.json</c>).
    /// </summary>
    public static IReadOnlyList<Plan> SeedPlans { get; } =
    [
        new(1, "Freemium", PlanType.Freemium, 0m, BillingPeriod.Monthly, 1, 2, 100, false, false),
        new(2, "Pro", PlanType.Pro, 19.90m, BillingPeriod.Monthly, 3, 5, 2048, true, true),
        new(3, "Pro", PlanType.Pro, 199m, BillingPeriod.Annual, 3, 5, 2048, true, true),
        new(4, "Agency", PlanType.Agency, 59.90m, BillingPeriod.Monthly, 10, null, 10240, true, true),
        new(5, "Agency", PlanType.Agency, 599m, BillingPeriod.Annual, 10, null, 10240, true, true)
    ];

    /// <summary>
    ///     Configures the Subscriptions aggregates.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplySubscriptionsConfiguration(this ModelBuilder builder)
    {
        ConfigurePlan(builder.Entity<Plan>());
        ConfigureSubscription(builder.Entity<Subscription>());
        ConfigurePayment(builder.Entity<Payment>());
    }

    private static void ConfigurePlan(EntityTypeBuilder<Plan> entity)
    {
        entity.HasKey(plan => plan.Id);
        entity.Property(plan => plan.Id).IsRequired().ValueGeneratedNever();
        entity.Property(plan => plan.Name).HasMaxLength(SubscriptionsLimits.PlanNameMaxLength).IsRequired();
        entity.Property(plan => plan.Type)
            .HasConversion<string>().HasMaxLength(SubscriptionsLimits.EnumMaxLength).IsRequired();
        entity.Property(plan => plan.Price)
            .HasPrecision(SubscriptionsLimits.MoneyPrecision, SubscriptionsLimits.MoneyScale).IsRequired();
        entity.Property(plan => plan.BillingPeriod)
            .HasConversion<string>().HasMaxLength(SubscriptionsLimits.EnumMaxLength).IsRequired();
        entity.Property(plan => plan.MaxOlderAdults).IsRequired();
        entity.Property(plan => plan.MaxFamilyMembers);
        entity.Property(plan => plan.MaxStorageMb).IsRequired();
        entity.Property(plan => plan.PdfExport).IsRequired();
        entity.Property(plan => plan.EmailReminders).IsRequired();
        entity.Property(plan => plan.Active).IsRequired();
        entity.HasData(SeedPlans);
    }

    private static void ConfigureSubscription(EntityTypeBuilder<Subscription> entity)
    {
        entity.HasKey(subscription => subscription.Id);
        entity.Property(subscription => subscription.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(subscription => subscription.UserId).IsRequired();
        entity.HasIndex(subscription => subscription.UserId);
        entity.Property(subscription => subscription.PlanId).IsRequired();
        entity.HasOne<Plan>().WithMany().HasForeignKey(subscription => subscription.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(subscription => subscription.StartDate).IsRequired();
        entity.Property(subscription => subscription.EndDate);
        entity.Property(subscription => subscription.Status)
            .HasConversion<string>().HasMaxLength(SubscriptionsLimits.EnumMaxLength).IsRequired();
        entity.Ignore(subscription => subscription.IsCurrent);
    }

    private static void ConfigurePayment(EntityTypeBuilder<Payment> entity)
    {
        entity.HasKey(payment => payment.Id);
        entity.Property(payment => payment.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(payment => payment.SubscriptionId).IsRequired();
        entity.HasOne<Subscription>().WithMany().HasForeignKey(payment => payment.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);
        entity.Property(payment => payment.Amount)
            .HasPrecision(SubscriptionsLimits.MoneyPrecision, SubscriptionsLimits.MoneyScale).IsRequired();
        entity.Property(payment => payment.PaymentMethod)
            .HasConversion<string>().HasMaxLength(SubscriptionsLimits.EnumMaxLength).IsRequired();
        entity.Property(payment => payment.TransactionId).HasMaxLength(SubscriptionsLimits.TransactionIdMaxLength);
        entity.Property(payment => payment.Status)
            .HasConversion<string>().HasMaxLength(SubscriptionsLimits.EnumMaxLength).IsRequired();
        entity.Property(payment => payment.PaidAt).IsRequired();
    }
}
