using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Plan of the catalog.
/// </summary>
/// <param name="Id">Plan identifier.</param>
/// <param name="Name">Commercial name.</param>
/// <param name="Type">Freemium, Pro or Agency.</param>
/// <param name="Price">Price in soles (PEN) for one billing period; 0 is the free plan.</param>
/// <param name="BillingPeriod">Monthly or Annual.</param>
/// <param name="MaxOlderAdults">Older adults a caregiver can manage.</param>
/// <param name="MaxFamilyMembers">Family members per older adult; <c>null</c> means unlimited.</param>
/// <param name="MaxStorageMb">Storage for evidences, in megabytes.</param>
/// <param name="PdfExport">Whether the summary can be exported to PDF.</param>
/// <param name="EmailReminders">Whether email reminders are sent.</param>
/// <param name="Active">Whether the plan can be contracted.</param>
public record PlanResource(
    int Id,
    string Name,
    PlanType Type,
    decimal Price,
    BillingPeriod BillingPeriod,
    int MaxOlderAdults,
    int? MaxFamilyMembers,
    int MaxStorageMb,
    bool PdfExport,
    bool EmailReminders,
    bool Active);
