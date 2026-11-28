using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Domain.Model.Commands;
using Vitalita.API.Subscriptions.Domain.Model.ValueObjects;
using Vitalita.API.Subscriptions.Interfaces.REST.Resources;

namespace Vitalita.API.Subscriptions.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="CreatePaymentResource" /> into a <see cref="CreatePaymentCommand" />.
/// </summary>
public static class CreatePaymentCommandFromResourceAssembler
{
    /// <summary>Converts the validated resource into the command.</summary>
    /// <exception cref="Domain.Model.Exceptions.PaymentMethodMismatchException">
    ///     Thrown when the token prefix does not match the payment method.
    /// </exception>
    public static CreatePaymentCommand ToCommandFromResource(Requester requester, CreatePaymentResource resource) =>
        new(requester, resource.SubscriptionId!.Value, new PaymentToken(resource.Token, resource.PaymentMethod!.Value));
}
