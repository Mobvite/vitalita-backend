using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to replace the metadata of a stored file.
/// </summary>
/// <param name="Id">Clinical asset identifier.</param>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult sent by the client; it must be the current one.</param>
/// <param name="Data">The new metadata.</param>
public record UpdateClinicalAssetCommand(int Id, Requester Requester, int OlderAdultId, ClinicalAssetData Data);
