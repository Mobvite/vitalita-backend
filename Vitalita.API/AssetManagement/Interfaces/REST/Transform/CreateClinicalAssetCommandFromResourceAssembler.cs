using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Interfaces.REST.Resources;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Interfaces.REST.Transform;

/// <summary>
///     Converts a <see cref="SaveClinicalAssetResource" /> into a <see cref="CreateClinicalAssetCommand" />.
/// </summary>
public static class CreateClinicalAssetCommandFromResourceAssembler
{
    /// <summary>
    ///     Converts the validated resource into the command.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="resource">The validated resource.</param>
    /// <returns>The command.</returns>
    public static CreateClinicalAssetCommand ToCommandFromResource(Requester requester,
        SaveClinicalAssetResource resource) =>
        new(requester, resource.OlderAdultId!.Value,
            ClinicalAssetDataFromResourceAssembler.ToDataFromResource(resource));
}
