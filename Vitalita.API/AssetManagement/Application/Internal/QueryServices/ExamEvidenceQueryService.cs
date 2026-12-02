using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Application.Internal.Policies;
using Vitalita.API.AssetManagement.Application.Services;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Application.Internal.QueryServices;

/// <summary>
///     Application service that handles the <see cref="ExamEvidence" /> queries.
/// </summary>
/// <remarks>
///     Reads need access to the older adult of the exam. A batch of exams (<c>?examId=1&amp;examId=2</c>) leaves out
///     the evidences the requester cannot read instead of failing.
/// </remarks>
/// <param name="evidenceRepository">Exam evidence repository.</param>
/// <param name="accessPolicy">Access rules for the files of an older adult.</param>
public class ExamEvidenceQueryService(IExamEvidenceRepository evidenceRepository, AssetAccessPolicy accessPolicy)
    : IExamEvidenceQueryService
{
    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ExamEvidence>,
        AssetManagementQueryError>> Handle(GetAllExamEvidencesQuery query,
        CancellationToken cancellationToken = default)
    {
        if (!query.Requester.IsAdmin) return ListFailure(AssetManagementQueryError.Forbidden);
        return ListSuccess(await evidenceRepository.FindAllAsync(cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ExamEvidence>,
        AssetManagementQueryError>> Handle(GetExamEvidencesByExamIdsQuery query,
        CancellationToken cancellationToken = default)
    {
        var examIds = query.ExamIds.Where(id => id > 0).Distinct().ToList();
        if (examIds.Count == 0) return ListSuccess([]);
        var evidences = await evidenceRepository.FindByExamIdsAsync(examIds, cancellationToken);
        if (query.Requester.IsAdmin) return ListSuccess(evidences);

        var readable = new HashSet<int>();
        foreach (var olderAdultId in evidences.Select(evidence => evidence.OlderAdultId).Distinct())
            if (await accessPolicy.CanReadAsync(query.Requester, olderAdultId, cancellationToken))
                readable.Add(olderAdultId);
        return ListSuccess(evidences.Where(evidence => readable.Contains(evidence.OlderAdultId)).ToList());
    }

    /// <inheritdoc />
    public async Task<Result<ExamEvidence, AssetManagementQueryError>> Handle(GetExamEvidenceByIdQuery query,
        CancellationToken cancellationToken = default) =>
        await ReadableAsync(await evidenceRepository.FindByIdAsync(query.Id, cancellationToken), query.Requester,
            cancellationToken);

    private static Result<IReadOnlyList<ExamEvidence>,
        AssetManagementQueryError> ListSuccess(IReadOnlyList<ExamEvidence> records) =>
        new Result<IReadOnlyList<ExamEvidence>, AssetManagementQueryError>.Success(records);

    private static Result<IReadOnlyList<ExamEvidence>,
        AssetManagementQueryError> ListFailure(AssetManagementQueryError error) =>
        new Result<IReadOnlyList<ExamEvidence>, AssetManagementQueryError>.Failure(error);

    private async Task<Result<ExamEvidence, AssetManagementQueryError>> ReadableAsync(ExamEvidence? record,
        Requester requester,
        CancellationToken cancellationToken)
    {
        if (record is null) return new Result<ExamEvidence,
            AssetManagementQueryError>.Failure(AssetManagementQueryError.NotFound);
        return await accessPolicy.CanReadAsync(requester, record.OlderAdultId, cancellationToken)
            ? new Result<ExamEvidence, AssetManagementQueryError>.Success(record)
            : new Result<ExamEvidence, AssetManagementQueryError>.Failure(AssetManagementQueryError.Forbidden);
    }
}
