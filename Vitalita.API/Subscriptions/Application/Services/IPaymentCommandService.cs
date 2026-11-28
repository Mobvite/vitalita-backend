using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Subscriptions.Application.Errors;
using Vitalita.API.Subscriptions.Domain.Model.Aggregates;
using Vitalita.API.Subscriptions.Domain.Model.Commands;

namespace Vitalita.API.Subscriptions.Application.Services;

/// <summary>
///     Command service of the <see cref="Payment" /> aggregate.
/// </summary>
public interface IPaymentCommandService
{
    /// <summary>
    ///     Charges the plan price of a subscription through the payment gateway.
    /// </summary>
    /// <returns>
    ///     The approved payment (the subscription is now active), or the failure. A declined charge is recorded as a
    ///     <c>Rejected</c> payment and returned as <see cref="PaymentCommandError.Declined" />.
    /// </returns>
    Task<Result<Payment, PaymentCommandFailure>> Handle(CreatePaymentCommand command,
        CancellationToken cancellationToken = default);
}
