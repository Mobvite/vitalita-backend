using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Command service of the <see cref="CareActivity" /> aggregate.
/// </summary>
public interface ICareActivityCommandService
{
    /// <summary>
    ///     Records a care activity.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<CareActivity, CareActivityCommandError>> Handle(CreateCareActivityCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a care activity.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<CareActivity, CareActivityCommandError>> Handle(UpdateCareActivityCommand command,
        CancellationToken cancellationToken = default);
}
