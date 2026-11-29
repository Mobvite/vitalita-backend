using System.ComponentModel.DataAnnotations;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST /subscriptions</c>. <c>startDate</c>, <c>endDate</c> and <c>status</c> in the body are ignored:
///     the server sets them.
/// </summary>
/// <param name="PlanId">The plan to contract (required).</param>
/// <param name="UserId">Optional; when sent it must be the authenticated user.</param>
public record CreateSubscriptionResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? PlanId,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? UserId = null);
