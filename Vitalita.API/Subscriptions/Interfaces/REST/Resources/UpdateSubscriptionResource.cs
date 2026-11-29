using System.ComponentModel.DataAnnotations;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>PUT /subscriptions/{id}</c>: send <c>status: "Cancelled"</c> to cancel. <c>userId</c> and
///     <c>planId</c> are optional and cannot change; <c>startDate</c> and <c>endDate</c> are ignored.
/// </summary>
/// <param name="Status">The new status (required; only <c>Cancelled</c>, or the current status).</param>
/// <param name="UserId">Optional; it must be the current user of the subscription.</param>
/// <param name="PlanId">Optional; it must be the current plan of the subscription.</param>
public record UpdateSubscriptionResource(
    [Required(ErrorMessage = "RequiredField")]
    SubscriptionStatus? Status,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? UserId = null,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? PlanId = null);
