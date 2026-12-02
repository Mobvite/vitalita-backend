using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveClinicalAssetResource" /> into a <see cref="UpdateClinicalAssetCommand" />.
/// </summary>
public static class UpdateClinicalAssetCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="id">Clinical asset identifier (from the route).</param>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static UpdateClinicalAssetCommand ToCommandFromResource(int id, Requester requester,
        SaveClinicalAssetResource resource) =>
        new(id, requester, resource.OlderAdultId!.Value,
            ClinicalAssetDataFromResourceAssembler.ToDataFromResource(resource));
}
