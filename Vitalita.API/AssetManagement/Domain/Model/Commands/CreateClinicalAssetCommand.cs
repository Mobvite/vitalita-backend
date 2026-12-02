using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Domain.Model.Commands;

/// <summary>
///     Command to register a stored file.
/// </summary>
/// <param name="Requester">The authenticated user.</param>
/// <param name="OlderAdultId">Older adult owner of the file.</param>
/// <param name="Data">The file metadata.</param>
public record CreateClinicalAssetCommand(Requester Requester, int OlderAdultId, ClinicalAssetData Data);
