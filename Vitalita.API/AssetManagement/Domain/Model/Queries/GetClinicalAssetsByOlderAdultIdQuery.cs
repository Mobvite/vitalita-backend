using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list the stored files of an older adult.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult identifier.</param>
/// <param name="AssetType">Optional filter by type.</param>
public record GetClinicalAssetsByOlderAdultIdQuery(Requester Requester, int OlderAdultId, AssetType? AssetType);
