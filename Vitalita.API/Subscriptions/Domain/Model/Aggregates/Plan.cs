using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Aggregates;

/// <summary>
///     Plan aggregate root: a product of the catalog with its price, billing period and limits.
/// </summary>
/// <remarks>
///     <list type="bullet">
///         <item><description>The catalog is seeded by the migration; there are no endpoints to change it.</description></item>
///         <item><description>The price is in soles (<c>PEN</c>); <c>0</c> is the free plan, which is never charged.</description></item>
///         <item><description><see cref="MaxFamilyMembers" /> <c>null</c> means unlimited.</description></item>
///     </list>
/// </remarks>
public class Plan
{
    /// <summary>
    ///     Protected parameterless constructor for EF Core.
    /// </summary>
    protected Plan()
    {
        Name = string.Empty;
    }

    /// <summary>
    ///     Creates a plan (used by the seed data and the tests).
    /// </summary>
    /// <exception cref="ArgumentException">Thrown when the name is missing.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the price or a limit is negative.</exception>
    public Plan(int id, string name, PlanType type, decimal price, BillingPeriod billingPeriod, int maxOlderAdults,
        int? maxFamilyMembers, int maxStorageMb, bool pdfExport, bool emailReminders, bool active = true) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        ArgumentOutOfRangeException.ThrowIfNegative(maxOlderAdults);
        ArgumentOutOfRangeException.ThrowIfNegative(maxStorageMb);
        if (maxFamilyMembers is { } members) ArgumentOutOfRangeException.ThrowIfNegative(members);

        Id = id;
        Name = name.Trim();
        Type = type;
        Price = price;
        BillingPeriod = billingPeriod;
        MaxOlderAdults = maxOlderAdults;
        MaxFamilyMembers = maxFamilyMembers;
        MaxStorageMb = maxStorageMb;
        PdfExport = pdfExport;
        EmailReminders = emailReminders;
        Active = active;
    }

    /// <summary>Gets the plan identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the commercial name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the tier.</summary>
    public PlanType Type { get; private set; }

    /// <summary>Gets the price in soles for one billing period.</summary>
    public decimal Price { get; private set; }

    /// <summary>Gets how often the plan is paid.</summary>
    public BillingPeriod BillingPeriod { get; private set; }

    /// <summary>Gets the number of older adults a caregiver can manage.</summary>
    public int MaxOlderAdults { get; private set; }

    /// <summary>Gets the family members per older adult, or <c>null</c> for unlimited.</summary>
    public int? MaxFamilyMembers { get; private set; }

    /// <summary>Gets the storage for evidences, in megabytes.</summary>
    public int MaxStorageMb { get; private set; }

    /// <summary>Gets a value indicating whether the plan can export the summary to PDF.</summary>
    public bool PdfExport { get; private set; }

    /// <summary>Gets a value indicating whether the plan sends email reminders.</summary>
    public bool EmailReminders { get; private set; }

    /// <summary>Gets a value indicating whether the plan can be contracted.</summary>
    public bool Active { get; private set; }

    /// <summary>Gets a value indicating whether the plan is free (it is never charged).</summary>
    public bool IsFree => Price == 0;

    /// <summary>Gets the price in cents (céntimos), the unit used by Culqi.</summary>
    public int AmountInCents => (int)decimal.Round(Price * 100, MidpointRounding.AwayFromZero);

    /// <summary>
    ///     Computes the end of a paid period that starts at an instant.
    /// </summary>
    /// <param name="from">Start of the period (UTC).</param>
    /// <returns>One calendar month or one calendar year later.</returns>
    public DateTime PeriodEndFrom(DateTime from) =>
        BillingPeriod == BillingPeriod.Annual ? from.AddYears(1) : from.AddMonths(1);
}
