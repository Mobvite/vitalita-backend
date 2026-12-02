using Vitalita.API.AssetManagement.Application.Errors;
using Vitalita.API.AssetManagement.Domain.Model.Commands;
using Vitalita.API.AssetManagement.Domain.Model.Queries;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Application.Patterns;
using Vitalita.API.Shared.Domain.Model.ValueObjects;
using Vitalita.API.Tests.AssetManagement.Fakes;

namespace Vitalita.API.Tests.AssetManagement.Application.Internal;

/// <summary>
///     Command and query services of stored files, evidences and emergency reports.
/// </summary>
public class AssetManagementServicesTests
{
    private readonly AssetWorld _world = new();

    private static TError FailureOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Failure>(result).Error;

    private static TValue SuccessOf<TValue, TError>(Result<TValue, TError> result) =>
        Assert.IsType<Result<TValue, TError>.Success>(result).Value;

    private static CreateClinicalAssetCommand NewAsset(Requester requester, int olderAdultId = AssetWorld.OlderAdult,
        string url = AssetWorld.Url, string contentType = "image/png") =>
        new(requester, olderAdultId, AssetWorld.Photo(url, contentType));

    // Clinical assets

    [Fact]
    public async Task CreateAsset_ByCaregiver_UsesTheRequesterAndTheServerInstant()
    {
        var asset = SuccessOf(await _world.AssetCommands().Handle(NewAsset(AssetWorld.Caregiver)));

        Assert.Equal(AssetWorld.Caregiver.UserId, asset.UploadedByUserId);
        Assert.Equal(AssetWorld.Now, asset.UploadedAt);
        Assert.Equal(1, _world.UnitOfWork.CompleteCalls);
    }

    [Fact]
    public async Task CreateAsset_Rules()
    {
        var service = _world.AssetCommands();

        Assert.Equal(ClinicalAssetCommandError.Forbidden, FailureOf(await service.Handle(NewAsset(AssetWorld.Family))));
        Assert.Equal(ClinicalAssetCommandError.Forbidden,
            FailureOf(await service.Handle(NewAsset(AssetWorld.OtherCaregiver))));
        Assert.Equal(ClinicalAssetCommandError.OlderAdultNotFound,
            FailureOf(await service.Handle(NewAsset(AssetWorld.Admin, 999))));
        Assert.Equal(ClinicalAssetCommandError.UnsupportedContentType,
            FailureOf(await service.Handle(NewAsset(AssetWorld.Caregiver, contentType: "text/html"))));
        Assert.Equal(ClinicalAssetCommandError.InvalidStorageUrl,
            FailureOf(await service.Handle(NewAsset(AssetWorld.Caregiver, url: "https://example.com/a.png"))));
        Assert.Empty(_world.Assets.All);
    }

    [Fact]
    public async Task UpdateAsset_Rules()
    {
        var asset = await _world.AssetAsync();
        var service = _world.AssetCommands();

        Assert.Equal(ClinicalAssetCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateClinicalAssetCommand(99, AssetWorld.Caregiver, AssetWorld.OlderAdult, AssetWorld.Photo()))));
        Assert.Equal(ClinicalAssetCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateClinicalAssetCommand(asset.Id, AssetWorld.Family, AssetWorld.OlderAdult, AssetWorld.Photo()))));
        Assert.Equal(ClinicalAssetCommandError.OlderAdultChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateClinicalAssetCommand(asset.Id, AssetWorld.Caregiver, AssetWorld.OtherOlderAdult,
                AssetWorld.Photo()))));
        SuccessOf(await service.Handle(new UpdateClinicalAssetCommand(asset.Id, AssetWorld.Caregiver,
            AssetWorld.OlderAdult, AssetWorld.Photo(contentType: "image/webp"))));
    }

    [Fact]
    public async Task AssetQueries_ForCaregiverAndFamily_NotForOthers()
    {
        var asset = await _world.AssetAsync();
        await _world.AssetAsync(AssetWorld.OtherOlderAdult);
        var service = _world.AssetQueries();

        Assert.Equal([asset], SuccessOf(await service.Handle(new GetClinicalAssetsByOlderAdultIdQuery(AssetWorld.Family,
            AssetWorld.OlderAdult, AssetType.ExamImage))));
        Assert.Empty(SuccessOf(await service.Handle(new GetClinicalAssetsByOlderAdultIdQuery(AssetWorld.Caregiver,
            AssetWorld.OlderAdult, AssetType.ClinicalDocument))));
        Assert.Equal(AssetManagementQueryError.Forbidden, FailureOf(await service.Handle(
            new GetClinicalAssetsByOlderAdultIdQuery(AssetWorld.Outsider, AssetWorld.OlderAdult, null))));
        Assert.Equal(AssetManagementQueryError.Forbidden,
            FailureOf(await service.Handle(new GetAllClinicalAssetsQuery(AssetWorld.Caregiver, null))));
        Assert.Equal(2, SuccessOf(await service.Handle(new GetAllClinicalAssetsQuery(AssetWorld.Admin, null))).Count);
        Assert.Equal(AssetManagementQueryError.NotFound,
            FailureOf(await service.Handle(new GetClinicalAssetByIdQuery(AssetWorld.Caregiver, 99))));
    }

    // Exam evidences

    [Fact]
    public async Task CreateEvidence_LinksAFileOfTheSameOlderAdult_Once()
    {
        var asset = await _world.AssetAsync();
        var service = _world.EvidenceCommands();

        var evidence = SuccessOf(await service.Handle(new CreateExamEvidenceCommand(AssetWorld.Caregiver,
            AssetWorld.Exam, asset.Id, "Laboratorio")));
        Assert.Equal(AssetWorld.OlderAdult, evidence.OlderAdultId);

        Assert.Equal(ExamEvidenceCommandError.DuplicateEvidence, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Caregiver, AssetWorld.Exam, asset.Id, null))));
    }

    [Fact]
    public async Task CreateEvidence_Rules()
    {
        var asset = await _world.AssetAsync();
        var otherAsset = await _world.AssetAsync(AssetWorld.OtherOlderAdult);
        var service = _world.EvidenceCommands();

        Assert.Equal(ExamEvidenceCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Family, AssetWorld.Exam, asset.Id, null))));
        Assert.Equal(ExamEvidenceCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Caregiver, AssetWorld.OtherExam, otherAsset.Id, null))));
        Assert.Equal(ExamEvidenceCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Caregiver, 999, asset.Id, null))));
        Assert.Equal(ExamEvidenceCommandError.ExamNotFound, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Admin, 999, asset.Id, null))));
        Assert.Equal(ExamEvidenceCommandError.AssetNotFound, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Caregiver, AssetWorld.Exam, otherAsset.Id, null))));
        Assert.Equal(ExamEvidenceCommandError.AssetNotFound, FailureOf(await service.Handle(
            new CreateExamEvidenceCommand(AssetWorld.Caregiver, AssetWorld.Exam, 999, null))));
    }

    [Fact]
    public async Task UpdateEvidence_OnlyTheDescription()
    {
        var asset = await _world.AssetAsync();
        var evidence = SuccessOf(await _world.EvidenceCommands().Handle(new CreateExamEvidenceCommand(
            AssetWorld.Caregiver, AssetWorld.Exam, asset.Id, null)));
        var service = _world.EvidenceCommands();

        Assert.Equal(ExamEvidenceCommandError.LinkChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateExamEvidenceCommand(evidence.Id, AssetWorld.Caregiver, AssetWorld.OtherExam, asset.Id, "x"))));
        Assert.Equal(ExamEvidenceCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateExamEvidenceCommand(evidence.Id, AssetWorld.Family, AssetWorld.Exam, asset.Id, "x"))));
        var updated = SuccessOf(await service.Handle(new UpdateExamEvidenceCommand(evidence.Id, AssetWorld.Caregiver,
            AssetWorld.Exam, asset.Id, "Resultado entregado")));
        Assert.Equal("Resultado entregado", updated.Description);
    }

    [Fact]
    public async Task EvidenceQueries_ByExamIds_LeaveOutWhatTheRequesterCannotRead()
    {
        var asset = await _world.AssetAsync();
        var otherAsset = await _world.AssetAsync(AssetWorld.OtherOlderAdult);
        var mine = SuccessOf(await _world.EvidenceCommands().Handle(new CreateExamEvidenceCommand(AssetWorld.Caregiver,
            AssetWorld.Exam, asset.Id, null)));
        SuccessOf(await _world.EvidenceCommands().Handle(new CreateExamEvidenceCommand(AssetWorld.OtherCaregiver,
            AssetWorld.OtherExam, otherAsset.Id, null)));
        var service = _world.EvidenceQueries();
        int[] both = [AssetWorld.Exam, AssetWorld.OtherExam];

        Assert.Equal([mine], SuccessOf(await service.Handle(new GetExamEvidencesByExamIdsQuery(AssetWorld.Family, both))));
        Assert.Empty(SuccessOf(await service.Handle(new GetExamEvidencesByExamIdsQuery(AssetWorld.Outsider, both))));
        Assert.Equal(2, SuccessOf(await service.Handle(new GetExamEvidencesByExamIdsQuery(AssetWorld.Admin, both))).Count);
        Assert.Equal(AssetManagementQueryError.Forbidden,
            FailureOf(await service.Handle(new GetAllExamEvidencesQuery(AssetWorld.Caregiver))));
        Assert.Equal(AssetManagementQueryError.Forbidden,
            FailureOf(await service.Handle(new GetExamEvidenceByIdQuery(AssetWorld.OtherCaregiver, mine.Id))));
    }

    // Emergency reports

    [Theory]
    [InlineData(EmergencyReportStatus.Generated)]
    [InlineData(EmergencyReportStatus.Failed)]
    public async Task CreateReport_ByFamilyOrCaregiver_InAnyStatus_WithAnEmptyFileUrl(EmergencyReportStatus status)
    {
        var service = _world.ReportCommands();

        var byFamily = SuccessOf(await service.Handle(new CreateEmergencyReportCommand(AssetWorld.Family,
            AssetWorld.OlderAdult, status, "")));
        var byCaregiver = SuccessOf(await service.Handle(new CreateEmergencyReportCommand(AssetWorld.Caregiver,
            AssetWorld.OlderAdult, status, null)));

        Assert.Equal(AssetWorld.Family.UserId, byFamily.GeneratedByUserId);
        Assert.Equal(AssetWorld.Now, byFamily.GeneratedAt);
        Assert.Equal(string.Empty, byCaregiver.FileUrl);
    }

    [Fact]
    public async Task CreateReport_Rules()
    {
        var service = _world.ReportCommands();

        Assert.Equal(EmergencyReportCommandError.Forbidden, FailureOf(await service.Handle(
            new CreateEmergencyReportCommand(AssetWorld.Outsider, AssetWorld.OlderAdult, EmergencyReportStatus.Generated,
                ""))));
        Assert.Equal(EmergencyReportCommandError.OlderAdultNotFound, FailureOf(await service.Handle(
            new CreateEmergencyReportCommand(AssetWorld.Admin, 999, EmergencyReportStatus.Generated, ""))));
        Assert.Equal(EmergencyReportCommandError.InvalidFileUrl, FailureOf(await service.Handle(
            new CreateEmergencyReportCommand(AssetWorld.Caregiver, AssetWorld.OlderAdult,
                EmergencyReportStatus.Generated, "https://example.com/r.pdf"))));
    }

    [Fact]
    public async Task UpdateReport_OnlyTheAuthor_AndFinalStatuses()
    {
        var report = SuccessOf(await _world.ReportCommands().Handle(new CreateEmergencyReportCommand(AssetWorld.Family,
            AssetWorld.OlderAdult, EmergencyReportStatus.Pending, null)));
        var service = _world.ReportCommands();

        Assert.Equal(EmergencyReportCommandError.Forbidden, FailureOf(await service.Handle(
            new UpdateEmergencyReportCommand(report.Id, AssetWorld.Caregiver, AssetWorld.OlderAdult,
                EmergencyReportStatus.Generated, ""))));
        Assert.Equal(EmergencyReportCommandError.NotFound, FailureOf(await service.Handle(
            new UpdateEmergencyReportCommand(99, AssetWorld.Family, AssetWorld.OlderAdult,
                EmergencyReportStatus.Generated, ""))));
        SuccessOf(await service.Handle(new UpdateEmergencyReportCommand(report.Id, AssetWorld.Family,
            AssetWorld.OlderAdult, EmergencyReportStatus.Generated, AssetWorld.Url)));
        Assert.Equal(EmergencyReportCommandError.StatusTransitionNotAllowed, FailureOf(await service.Handle(
            new UpdateEmergencyReportCommand(report.Id, AssetWorld.Family, AssetWorld.OlderAdult,
                EmergencyReportStatus.Failed, ""))));
        Assert.Equal(EmergencyReportCommandError.OlderAdultChangeNotAllowed, FailureOf(await service.Handle(
            new UpdateEmergencyReportCommand(report.Id, AssetWorld.Admin, AssetWorld.OtherOlderAdult,
                EmergencyReportStatus.Generated, ""))));
    }

    [Fact]
    public async Task ReportQueries_ForCaregiverAndFamily_NotForOthers()
    {
        var report = SuccessOf(await _world.ReportCommands().Handle(new CreateEmergencyReportCommand(
            AssetWorld.Caregiver, AssetWorld.OlderAdult, EmergencyReportStatus.Generated, "")));
        var service = _world.ReportQueries();

        Assert.Equal([report], SuccessOf(await service.Handle(new GetEmergencyReportsByOlderAdultIdQuery(
            AssetWorld.Family, AssetWorld.OlderAdult, EmergencyReportStatus.Generated))));
        Assert.Empty(SuccessOf(await service.Handle(new GetEmergencyReportsByOlderAdultIdQuery(AssetWorld.Caregiver,
            AssetWorld.OlderAdult, EmergencyReportStatus.Failed))));
        Assert.Equal(AssetManagementQueryError.Forbidden, FailureOf(await service.Handle(
            new GetEmergencyReportsByOlderAdultIdQuery(AssetWorld.OtherCaregiver, AssetWorld.OlderAdult, null))));
        Assert.Equal(AssetManagementQueryError.Forbidden,
            FailureOf(await service.Handle(new GetAllEmergencyReportsQuery(AssetWorld.Family, null))));
    }
}
