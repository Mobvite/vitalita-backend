namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Payment methods accepted through Culqi.
/// </summary>
public enum PaymentMethod
{
    /// <summary>Credit or debit card (Culqi token <c>tkn_...</c>).</summary>
    CreditCard,

    /// <summary>Yape (Culqi token <c>ype_...</c>).</summary>
    Yape
}
