using System.Text;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Application.Internal.OutboundServices;

/// <summary>
///     Data of a charge sent to the <see cref="IPaymentGateway" />.
/// </summary>
/// <param name="AmountInCents">Amount in cents (céntimos), computed from the plan.</param>
/// <param name="CurrencyCode">ISO currency code (<c>PEN</c>).</param>
/// <param name="Email">Email of the customer.</param>
/// <param name="Token">The single-use card or Yape token.</param>
/// <param name="Description">Description shown in the gateway dashboard.</param>
/// <param name="SubscriptionId">Paid subscription, sent as metadata.</param>
public record ChargeRequest(
    int AmountInCents,
    string CurrencyCode,
    string Email,
    PaymentToken Token,
    string Description,
    int SubscriptionId)
{
    /// <summary>
    ///     Prints the members without the token and the email, so the request can be logged safely.
    /// </summary>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"AmountInCents = {AmountInCents}, CurrencyCode = {CurrencyCode}, " +
                       $"PaymentMethod = {Token.Method}, SubscriptionId = {SubscriptionId}");
        return true;
    }
}
