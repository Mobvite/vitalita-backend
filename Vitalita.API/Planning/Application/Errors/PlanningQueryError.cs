namespace Vitalita.API.Planning.Application.Errors;

/// <summary>
///     Errors that can occur when a Planning query is handled.
/// </summary>
public enum PlanningQueryError
{
    /// <summary>
    ///     The record does not exist.
    /// </summary>
    NotFound,

    /// <summary>
    ///     The requester cannot read the record, or the filter points to data they cannot read.
    /// </summary>
    Forbidden
}
