using Vitalita.API.Subscriptions.Domain.Model.Aggregates;

namespace Vitalita.API.Subscriptions.Application.Errors;

/// <summary>
///     Failure of a payment command, with the data the client needs to explain a declined charge.
/// </summary>
/// <param name="Error">The error.</param>
/// <param name="GatewayMessage">Message for the customer given by the gateway (declined charges only).</param>
/// <param name="Payment">The <c>Rejected</c> payment that was recorded (declined charges only).</param>
public record PaymentCommandFailure(PaymentCommandError Error, string? GatewayMessage = null, Payment? Payment = null);
