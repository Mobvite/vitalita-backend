using Microsoft.EntityFrameworkCore;
using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Application.Internal.Policies;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Repositories;
using Vitalita.API.Shared.Domain.Services;

namespace Vitalita.API.AssetManagement.Application.Internal.CommandServices;

/// <summary>
///     Application service that handles the <see cref="ClinicalAsset" /> commands (US19).
/// </summary>
/// <remarks>
///     Only the caregiver in charge (or an administrator) registers files. The file is uploaded by the browser to
///     Cloudinary; the API validates and stores its URL and metadata.
/// </remarks>
/// <param name="assetRepository">Clinical asset repository.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
/// <param name="clock">Clock.</param>
/// <param name="unitOfWork">Unit of work.</param>
/// <param name="logger">Logger.</param>
public class ClinicalAssetCommandService(
    IClinicalAssetRepository assetRepository,
    AssetAccessPolicy accessPolicy,
    IClock clock,
    IUnitOfWork unitOfWork,
    ILogger<ClinicalAssetCommandService> logger)
    : IClinicalAssetCommandService
{
    /// <inheritdoc />
    public async Task<Result<ClinicalAsset, ClinicalAssetCommandError>> Handle(CreateClinicalAssetCommand command,
        CancellationToken cancellationToken = default)
    {
        switch (await accessPolicy.CheckNewRecordAsync(command.Requester, command.OlderAdultId,
                    cancellationToken: cancellationToken))
        {
            case NewAssetRecordAccess.Forbidden: return Fail(ClinicalAssetCommandError.Forbidden);
            case NewAssetRecordAccess.OlderAdultNotFound: return Fail(ClinicalAssetCommandError.OlderAdultNotFound);
        }

        ClinicalAsset asset;
        try
        {
            asset = new ClinicalAsset(command.OlderAdultId, command.Requester.UserId, command.Data, clock.UtcNow);
        }
        catch (UnsupportedContentTypeException)
        {
            return Fail(ClinicalAssetCommandError.UnsupportedContentType);
        }
        catch (InvalidStorageUrlException)
        {
            return Fail(ClinicalAssetCommandError.InvalidStorageUrl);
        }

        try
        {
            await assetRepository.AddAsync(asset, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            logger.LogInformation("Clinical asset {AssetId} registered for older adult {OlderAdultId}", asset.Id,
                asset.OlderAdultId);
            return new Result<ClinicalAsset, ClinicalAssetCommandError>.Success(asset);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while registering a clinical asset");
            return Fail(ClinicalAssetCommandError.UnexpectedError);
        }
    }

    /// <inheritdoc />
    public async Task<Result<ClinicalAsset, ClinicalAssetCommandError>> Handle(UpdateClinicalAssetCommand command,
        CancellationToken cancellationToken = default)
    {
        var asset = await assetRepository.FindByIdAsync(command.Id, cancellationToken);
        if (asset is null) return Fail(ClinicalAssetCommandError.NotFound);
        if (!await accessPolicy.CanWriteAsync(command.Requester, asset.OlderAdultId, cancellationToken))
            return Fail(ClinicalAssetCommandError.Forbidden);

        try
        {
            asset.Update(command.OlderAdultId, command.Data);
        }
        catch (OlderAdultChangeNotAllowedException)
        {
            return Fail(ClinicalAssetCommandError.OlderAdultChangeNotAllowed);
        }
        catch (UnsupportedContentTypeException)
        {
            return Fail(ClinicalAssetCommandError.UnsupportedContentType);
        }
        catch (InvalidStorageUrlException)
        {
            return Fail(ClinicalAssetCommandError.InvalidStorageUrl);
        }

        try
        {
            assetRepository.Update(asset);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<ClinicalAsset, ClinicalAssetCommandError>.Success(asset);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update failed while updating clinical asset {AssetId}", command.Id);
            return Fail(ClinicalAssetCommandError.UnexpectedError);
        }
    }

    private static Result<ClinicalAsset, ClinicalAssetCommandError> Fail(ClinicalAssetCommandError error) =>
        new Result<ClinicalAsset, ClinicalAssetCommandError>.Failure(error);
}
