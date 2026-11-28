namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to get a plan (public).
/// </summary>
/// <param name="Id">Plan identifier.</param>
public record GetPlanByIdQuery(int Id);
