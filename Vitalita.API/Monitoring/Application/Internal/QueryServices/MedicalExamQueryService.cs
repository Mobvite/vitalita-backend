using Vitalita.API.Monitoring.Application.Errors;
using Vitalita.API.Monitoring.Application.Internal.Policies;
using Vitalita.API.Monitoring.Application.Services;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.Queries;
using Vitalita.API.Monitoring.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;

namespace Vitalita.API.Monitoring.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="MedicalExam" /> queries.
/// </summary>
/// <remarks>
///     Reads need the caregiver in charge or a family member with an active access (administrators read
///     everything). An older adult the requester cannot read, or that does not exist, is <c>Forbidden</c>.
/// </remarks>
/// <param name="examRepository">MedicalExam repository.</param>
/// <param name="accessPolicy">Access rules for the records of an older adult.</param>
public class MedicalExamQueryService(
    IMedicalExamRepository examRepository,
    OlderAdultAccessPolicy accessPolicy)
    : IMedicalExamQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>> Handle(GetAllMedicalExamsQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(await examRepository.FindAllAsync(query.Category, query.Status, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>> Handle(
        GetMedicalExamsByOlderAdultIdQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!await accessPolicy.CanReadAsync(query.Requester, query.OlderAdultId, cancellationToken))
            return ListFailure(MonitoringQueryError.Forbidden);
        return ListSuccess(
            await examRepository.FindByOlderAdultIdAsync(query.OlderAdultId, query.Category, query.Status,
                cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<MedicalExam, MonitoringQueryError>> Handle(GetMedicalExamByIdQuery query,
        CancellationToken cancellationToken = default)
    {
        var record = await examRepository.FindByIdAsync(query.Id, cancellationToken);
        if (record is null) return new Result<MedicalExam, MonitoringQueryError>.Failure(MonitoringQueryError.NotFound);
        return await accessPolicy.CanReadAsync(query.Requester, record.OlderAdultId, cancellationToken)
            ? new Result<MedicalExam, MonitoringQueryError>.Success(record)
            : new Result<MedicalExam, MonitoringQueryError>.Failure(MonitoringQueryError.Forbidden);
    }

    private static Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>
        ListSuccess(IReadOnlyList<MedicalExam> records) =>
        new Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>.Success(records);

    private static Result<IReadOnlyList<MedicalExam>, MonitoringQueryError> ListFailure(MonitoringQueryError error) =>
        new Result<IReadOnlyList<MedicalExam>, MonitoringQueryError>.Failure(error);
}
