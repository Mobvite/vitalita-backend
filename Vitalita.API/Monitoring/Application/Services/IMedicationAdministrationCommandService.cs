using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Commands;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Services;

/// <summary>
///     Command service of the <see cref="MedicationAdministration" /> aggregate.
/// </summary>
public interface IMedicationAdministrationCommandService
{
    /// <summary>
    ///     Records a medication administration (a dose).
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The created record or the error.</returns>
    Task<Result<MedicationAdministration,
        MedicationAdministrationCommandError>> Handle(CreateMedicationAdministrationCommand command,
        CancellationToken cancellationToken = default);

    /// <summary>
    ///     Replaces a medication administration.
    /// </summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">Token to cancel the asynchronous operation.</param>
    /// <returns>The updated record or the error.</returns>
    Task<Result<MedicationAdministration,
        MedicationAdministrationCommandError>> Handle(UpdateMedicationAdministrationCommand command,
        CancellationToken cancellationToken = default);
}
