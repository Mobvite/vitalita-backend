using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Queries;

/// <summary>
///     Query to list every stored file (administrators only).
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="AssetType">Optional filter by type.</param>
public record GetAllClinicalAssetsQuery(Requester Requester, AssetType? AssetType);
