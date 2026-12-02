namespace Vitalita.API.AssetManagement.Application.Errors;

/// <summary>
///     Errors that can occur when an Asset Management query is handled.
/// </summary>
public enum AssetManagementQueryError
{
    /// <summary>
    ///     The record does not exist.
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot read the record, or the filter points to an older adult they cannot read.
    /// </summary>
    Forbidden
}
