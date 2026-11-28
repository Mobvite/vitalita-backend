using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to get a payment of the requester.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Payment identifier.</param>
public record GetPaymentByIdQuery(Requester Requester, int Id);
