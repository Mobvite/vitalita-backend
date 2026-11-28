namespace Vitalita.API.Subscriptions.Domain.Model.Queries;

/// <summary>
///     Query to list the plan catalog (public).
/// </summary>
/// <param name="Active">Optional filter by the active flag.</param>
public record GetAllPlansQuery(bool? Active);
