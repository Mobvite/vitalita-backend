using Vitalita.API.Planning.Application.Internal.OutboundServices;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.Planning.Application.Internal.Policies;

/// <summary>
///     Who can read and write the planning data of an older adult.
/// </summary>
/// <remarks>
///     Administrators can do everything. Otherwise reads need the caregiver in charge or a family member with an
///     active access, and writes need the caregiver in charge (both answered by the Profiles context).
/// </remarks>
/// <param name="profilesService">Outbound service to the Profiles context.</param>
public class PlanningAccessPolicy(IExternalProfilesService profilesService)
{
    /// <summary>
    ///     Checks whether the requester can read the reminders of an older adult.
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
    ///     Checks whether the requester can write the reminders of an older adult.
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
    ///     Checks whether the requester can add data to an older adult.
    /// </summary>
    /// <remarks>
    ///     Administrators get <see cref="NewPlanningRecordAccess.OlderAdultNotFound" /> when the older adult does not
    ///     exist; other users get <see cref="NewPlanningRecordAccess.Forbidden" />, so they cannot discover which
    ///     identifiers exist.
    /// </remarks>
    /// <param name="requester">The authenticated user.</param>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>Whether the record can be added.</returns>
    public async Task<NewPlanningRecordAccess> CheckNewRecordAsync(Requester requester, int olderAdultId,
        CancellationToken cancellationToken = default)
    {
        if (requester.IsAdmin)
            return await profilesService.ExistsOlderAdultAsync(olderAdultId, cancellationToken)
                ? NewPlanningRecordAccess.Allowed
                : NewPlanningRecordAccess.OlderAdultNotFound;

        return await profilesService.CanManageOlderAdultAsync(requester.UserId, olderAdultId, cancellationToken)
            ? NewPlanningRecordAccess.Allowed
            : NewPlanningRecordAccess.Forbidden;
    }

    /// <summary>
    ///     Checks whether a user can receive notifications about an older adult.
    /// </summary>
    /// <param name="recipientUserId">IAM user identifier of the recipient.</param>
    /// <param name="olderAdultId">Older adult identifier.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns><c>true</c> for the caregiver in charge and family members with an active access.</returns>
    public Task<bool> CanReceiveAsync(int recipientUserId, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        profilesService.CanReadOlderAdultAsync(recipientUserId, olderAdultId, cancellationToken);
}

/// <summary>
///     Result of <see cref="PlanningAccessPolicy.CheckNewRecordAsync" />.
/// </summary>
public enum NewPlanningRecordAccess
{
    /// <summary>The record can be added.</summary>
    Allowed,

    /// <summary>The requester is not the caregiver in charge (or the older adult does not exist).</summary>
    Forbidden,

    /// <summary>The older adult does not exist (administrators only).</summary>
    OlderAdultNotFound
}
