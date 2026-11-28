using System.Text;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Commands;

/// <summary>
///     Command to charge the plan of a subscription with a Culqi token.
/// </summary>
/// <remarks>There is no amount: it is always computed from the plan.</remarks>
/// <param name="Requester">The authenticated user; it must be the owner of the subscription.</param>
/// <param name="SubscriptionId">The subscription to pay.</param>
/// <param name="Token">The Culqi token (card or Yape). It is never stored or logged.</param>
public record CreatePaymentCommand(Requester Requester, int SubscriptionId, PaymentToken Token)
{
    /// <summary>
    ///     Prints the members without the token, so the command can be logged safely.
    /// </summary>
    protected virtual bool PrintMembers(StringBuilder builder)
    {
        builder.Append($"Requester = {Requester}, SubscriptionId = {SubscriptionId}, PaymentMethod = {Token.Method}");
        return true;
    }
}
