using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to get a stored file by identifier.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="Id">Clinical asset identifier.</param>
public record GetClinicalAssetByIdQuery(Requester Requester, int Id);
