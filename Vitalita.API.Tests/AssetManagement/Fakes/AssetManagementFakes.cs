using Microsoft.Extensions.Logging.Abstractions;
using Vitalita.API.AssetManagement.Application.Internal.CommandServices;
using Vitalita.API.AssetManagement.Application.Internal.OutboundServices;
using Vitalita.API.AssetManagement.Application.Internal.Policies;
using Vitalita.API.AssetManagement.Application.Internal.QueryServices;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.AssetManagement.Domain.Repositories;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Tests.IAM.Fakes;
using Vitalita.API.Tests.Profiles.Fakes;

namespace Vitalita.API.Tests.AssetManagement.Fakes;

internal sealed class InMemoryClinicalAssetRepository : InMemoryRepository<ClinicalAsset>, IClinicalAssetRepository
{
    public Task<IReadOnlyList<ClinicalAsset>> FindByOlderAdultIdAsync(int olderAdultId, AssetType? assetType = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ClinicalAsset>>(Items.Where(item =>
            item.OlderAdultId == olderAdultId && (assetType is null || item.AssetType == assetType)).ToList());

    public Task<IReadOnlyList<ClinicalAsset>> FindAllAsync(AssetType? assetType = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ClinicalAsset>>(Items
            .Where(item => assetType is null || item.AssetType == assetType).ToList());
}

internal sealed class InMemoryExamEvidenceRepository : InMemoryRepository<ExamEvidence>, IExamEvidenceRepository
{
    public Task<IReadOnlyList<ExamEvidence>> FindByExamIdsAsync(IReadOnlyCollection<int> examIds,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ExamEvidence>>(Items.Where(item => examIds.Contains(item.ExamId)).ToList());

    public Task<IReadOnlyList<ExamEvidence>> FindAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ExamEvidence>>(Items.ToList());

    public Task<bool> ExistsByExamIdAndAssetIdAsync(int examId, int assetId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(Items.Any(item => item.ExamId == examId && item.AssetId == assetId));
}

internal sealed class InMemoryEmergencyReportRepository
    : InMemoryRepository<EmergencyReport>, IEmergencyReportRepository
{
    public Task<IReadOnlyList<EmergencyReport>> FindByOlderAdultIdAsync(int olderAdultId,
        EmergencyReportStatus? status = null, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<EmergencyReport>>(Items.Where(item =>
            item.OlderAdultId == olderAdultId && (status is null || item.Status == status)).ToList());

    public Task<IReadOnlyList<EmergencyReport>> FindAllAsync(EmergencyReportStatus? status = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<EmergencyReport>>(Items.Where(item => status is null || item.Status == status)
            .ToList());
}

/// <summary>
///     Profiles answers for the Asset Management tests: which older adults exist, who manages them and who reads them.
/// </summary>
internal sealed class FakeAssetsProfilesService : IExternalProfilesService
{
    private readonly HashSet<int> _olderAdults = [];
    private readonly HashSet<(int UserId, int OlderAdultId)> _managers = [];
    private readonly HashSet<(int UserId, int OlderAdultId)> _readers = [];

    public FakeAssetsProfilesService WithOlderAdult(int olderAdultId, int caregiverUserId, params int[] familyUserIds)
    {
        _olderAdults.Add(olderAdultId);
        _managers.Add((caregiverUserId, olderAdultId));
        _readers.Add((caregiverUserId, olderAdultId));
        foreach (var familyUserId in familyUserIds) _readers.Add((familyUserId, olderAdultId));
        return this;
    }

    public Task<bool> ExistsOlderAdultAsync(int olderAdultId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_olderAdults.Contains(olderAdultId));

    public Task<bool> CanReadOlderAdultAsync(int userId, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_readers.Contains((userId, olderAdultId)));

    public Task<bool> CanManageOlderAdultAsync(int userId, int olderAdultId,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(_managers.Contains((userId, olderAdultId)));
}

/// <summary>
///     Monitoring answers for the tests: the older adult of each exam.
/// </summary>
internal sealed class FakeMonitoringService : IExternalMonitoringService
{
    private readonly Dictionary<int, int> _exams = [];

    public FakeMonitoringService WithExam(int examId, int olderAdultId)
    {
        _exams[examId] = olderAdultId;
        return this;
    }

    public Task<int?> GetExamOlderAdultIdAsync(int examId, CancellationToken cancellationToken = default) =>
        Task.FromResult(_exams.TryGetValue(examId, out var olderAdultId) ? olderAdultId : (int?)null);
}

/// <summary>
///     Asset Management world in memory. Older adult 1 is managed by caregiver user 1 and followed by family user 10;
///     older adult 2 is managed by caregiver user 2. Exam 100 belongs to older adult 1 and exam 200 to older adult 2.
/// </summary>
internal sealed class AssetWorld
{
    public static readonly DateTime Now = new(2026, 11, 11, 15, 0, 0, DateTimeKind.Utc);

    public const int OlderAdult = 1;
    public const int OtherOlderAdult = 2;
    public const int Exam = 100;
    public const int OtherExam = 200;
    public const string Url = "https://res.cloudinary.com/demo/image/upload/v1/vitalita/evidences/hemograma.jpg";

    public InMemoryClinicalAssetRepository Assets { get; } = new();
    public InMemoryExamEvidenceRepository Evidences { get; } = new();
    public InMemoryEmergencyReportRepository Reports { get; } = new();
    public FakeUnitOfWork UnitOfWork { get; } = new();
    public FixedClock Clock { get; } = new(Now);

    public FakeAssetsProfilesService Profiles { get; } = new FakeAssetsProfilesService()
        .WithOlderAdult(OlderAdult, 1, 10)
        .WithOlderAdult(OtherOlderAdult, 2);

    public FakeMonitoringService Monitoring { get; } = new FakeMonitoringService()
        .WithExam(Exam, OlderAdult)
        .WithExam(OtherExam, OtherOlderAdult);

    public AssetAccessPolicy Policy => new(Profiles);

    public static Requester Caregiver => new(1, Requester.CaregiverRole, "c1@vitalita.test");
    public static Requester OtherCaregiver => new(2, Requester.CaregiverRole, "c2@vitalita.test");
    public static Requester Outsider => new(3, Requester.CaregiverRole, "c3@vitalita.test");
    public static Requester Family => new(10, Requester.FamilyMemberRole, "f10@vitalita.test");
    public static Requester Admin => new(99, Requester.AdminRole, "admin@vitalita.test");

    public ClinicalAssetCommandService AssetCommands() =>
        new(Assets, Policy, Clock, UnitOfWork, NullLogger<ClinicalAssetCommandService>.Instance);

    public ExamEvidenceCommandService EvidenceCommands() =>
        new(Evidences, Assets, Monitoring, Policy, UnitOfWork, NullLogger<ExamEvidenceCommandService>.Instance);

    public EmergencyReportCommandService ReportCommands() =>
        new(Reports, Policy, Clock, UnitOfWork, NullLogger<EmergencyReportCommandService>.Instance);

    public ClinicalAssetQueryService AssetQueries() => new(Assets, Policy);

    public ExamEvidenceQueryService EvidenceQueries() => new(Evidences, Policy);

    public EmergencyReportQueryService ReportQueries() => new(Reports, Policy);

    public static ClinicalAssetData Photo(string url = Url, string contentType = "image/jpeg") =>
        new(" hemograma.jpg ", url, contentType, AssetType.ExamImage);

    /// <summary>Adds a file of an older adult directly to the repository.</summary>
    public async Task<ClinicalAsset> AssetAsync(int olderAdultId = OlderAdult)
    {
        var asset = new ClinicalAsset(olderAdultId, 1, Photo(), Now);
        await Assets.AddAsync(asset);
        return asset;
    }
}
