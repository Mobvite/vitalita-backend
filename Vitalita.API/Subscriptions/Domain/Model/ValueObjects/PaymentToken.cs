using Vitalita.API.Subscriptions.Domain.Model.Exceptions;

namespace Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

/// <summary>
///     Single-use Culqi token that represents the card or Yape account of the customer.
/// </summary>
/// <remarks>
///     The token prefix decides the payment method: <c>tkn_</c> is a card and <c>ype_</c> is Yape. The token is never
///     stored or logged (<see cref="ToString" /> hides it).
/// </remarks>
public sealed record PaymentToken
{
    private const string CardPrefix = "tkn_";
    private const string YapePrefix = "ype_";

    /// <summary>
    ///     Creates a token and checks that it matches the payment method.
    /// </summary>
    /// <param name="value">The token returned by Culqi Checkout.</param>
    /// <param name="method">The payment method declared by the client.</param>
    /// <exception cref="ArgumentException">Thrown when the token is empty.</exception>
    /// <exception cref="PaymentMethodMismatchException">Thrown when the prefix does not match the method.</exception>
    public PaymentToken(string value, PaymentMethod method)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var expectedPrefix = method == PaymentMethod.Yape ? YapePrefix : CardPrefix;
        if (!value.StartsWith(expectedPrefix, StringComparison.Ordinal)) throw new PaymentMethodMismatchException();
        Value = value;
        Method = method;
    }

    /// <summary>Gets the token.</summary>
    public string Value { get; }

    /// <summary>Gets the payment method of the token.</summary>
    public PaymentMethod Method { get; }

    /// <summary>Hides the token, so commands can be logged safely.</summary>
    public override string ToString() => $"{Method} token";
}
