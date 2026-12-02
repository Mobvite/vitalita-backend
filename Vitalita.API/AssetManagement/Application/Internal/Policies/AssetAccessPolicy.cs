using Vitalita.API.AssetManagement.Application.Internal.OutboundServices;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Application.Internal.Policies;

/// <summary>
///     Who can read and write the files and reports of an older adult.
/// </summary>
/// <remarks>
///     Administrators can do everything. Otherwise reads need the caregiver in charge or a family member with an
///     active access, and writes need the caregiver in charge (both answered by the Profiles context). The only
///     exception, decided for the emergency summary, is that readers can record an emergency report.
/// </remarks>
/// <param name="profilesService">Outbound service to the Profiles context.</param>
public class AssetAccessPolicy(IExternalProfilesService profilesService)
{
    /// <summary>
    ///     Checks whether the requester can read the files of an older adult.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns><c>true</c> for administrators, the caregiver in charge and family members with an active access.</returns>
    public async Task<bool> CanReadAsync(Requester requester, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        requester.IsAdmin ||
        await profilesService.CanReadOlderAdultAsync(requester.UserId, olderAdultId, cancellationToken);

    /// <summary>
    ///     Checks whether the requester can write the files of an older adult.
    /// </summary>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns><c>true</c> for administrators and the caregiver in charge.</returns>
    public async Task<bool> CanWriteAsync(Requester requester, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        requester.IsAdmin ||
        await profilesService.CanManageOlderAdultAsync(requester.UserId, olderAdultId, cancellationToken);

    /// <summary>
    ///     Checks whether the requester can add a record to an older adult.
    /// </summary>
    /// <remarks>
    ///     Administrators get <see cref="NewAssetRecordAccess.OlderAdultNotFound" /> when the older adult does not
    ///     exist; other users get <see cref="NewAssetRecordAccess.Forbidden" />, so they cannot discover which
    ///     identifiers exist.
    /// </remarks>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="readersAllowed"><c>true</c> to let family members with an active access add the record too.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>Whether the record can be added.</returns>
    public async Task<NewAssetRecordAccess> CheckNewRecordAsync(Requester requester, int olderAdultId,
        bool readersAllowed = false, CancellationToken cancellationToken = default)
    {
        if (requester.IsAdmin)
            return await profilesService.ExistsOlderAdultAsync(olderAdultId, cancellationToken)
                ? NewAssetRecordAccess.Allowed
                : NewAssetRecordAccess.OlderAdultNotFound;

        var allowed = readersAllowed
            ? await profilesService.CanReadOlderAdultAsync(requester.UserId, olderAdultId, cancellationToken)
            : await profilesService.CanManageOlderAdultAsync(requester.UserId, olderAdultId, cancellationToken);
        return allowed ? NewAssetRecordAccess.Allowed : NewAssetRecordAccess.Forbidden;
    }
}

/// <summary>
///     Result of <see cref="AssetAccessPolicy.CheckNewRecordAsync" />.
/// </summary>
public enum NewAssetRecordAccess
{
    /// <summary>The record can be added.</summary>
    Allowed,

    /// <summary>The requester cannot add records to the older adult (or it does not exist).</summary>
    Forbidden,

    /// <summary>The older adult does not exist (administrators only).</summary>
    OlderAdultNotFound
}
