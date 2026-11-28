using System.ComponentModel.DataAnnotations;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Resources;

/// <summary>
///     Body of <c>POST /payments</c>. There is no amount: the server charges the plan price. An <c>amount</c> in the
///     body is ignored.
/// </summary>
/// <param name="SubscriptionId">Subscription of the authenticated user to pay (required).</param>
/// <param name="PaymentMethod">CreditCard or Yape (required); it must match the token prefix.</param>
/// <param name="Token">Culqi token returned by Culqi Checkout: <c>tkn_...</c> (card) or <c>ype_...</c> (Yape).</param>
public record CreatePaymentResource(
    [Required(ErrorMessage = "RequiredField")]
    [Range(1, int.MaxValue, ErrorMessage = "InvalidIdentifier")]
    int? SubscriptionId,
    [Required(ErrorMessage = "RequiredField")]
    PaymentMethod? PaymentMethod,
    [Required(ErrorMessage = "RequiredField")]
    [StringLength(SubscriptionsLimits.PaymentTokenMaxLength, ErrorMessage = "PaymentTokenFormat")]
    [RegularExpression(SubscriptionsLimits.PaymentTokenPattern, ErrorMessage = "PaymentTokenFormat")]
    string Token);
