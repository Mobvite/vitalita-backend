namespace Vitalita.API.Subscriptions.Domain.Model.Exceptions;

/// <summary>
///     Thrown when the Culqi token does not belong to the payment method (<c>tkn_</c> for cards, <c>ype_</c> for Yape).
/// </summary>
public class PaymentMethodMismatchException()
    : ArgumentException("The payment token does not match the payment method.");
