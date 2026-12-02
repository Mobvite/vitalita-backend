using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.AssetManagement.Application.Services;

/// <summary>
///     Command service of the <see cref="ClinicalAsset" /> aggregate.
/// </summary>
public interface IClinicalAssetCommandService
{
    /// <summary>
    ///     Registers a stored file.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<ClinicalAsset, ClinicalAssetCommandError>> Handle(CreateClinicalAssetCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces the metadata of a stored file.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<ClinicalAsset, ClinicalAssetCommandError>> Handle(UpdateClinicalAssetCommand command,
        CancellationToken cancellationToken = default);
}
