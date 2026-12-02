using System.Net;
using Vitalita.API.IntegrationTests.Infrastructure;

namespace Vitalita.API.IntegrationTests;

/// <summary>
///     Asset Management (TS06, US19, US37): /clinical-assets, /exam-evidences and /emergency-reports. Bodies have the
///     shape the frontend sends; the files themselves are uploaded by the browser to Cloudinary.
/// </summary>
public sealed class AssetManagementEndpointsTests(VitalitaApiFactory factory) : ApiTestBase(factory)
{
    private const string PhotoUrl =
        "https://res.cloudinary.com/g195urb0/image/upload/v1790805236/vitalita/evidences/perfil-lipidico.webp";

    private sealed record World(Caregiver Caregiver, int OlderAdultId, FamilyMember Family, Caregiver Outsider);

    private async Task<World> GivenWorldAsync()
    {
        var caregiver = await Given.CaregiverAsync("asset-caregiver");
        var olderAdultId = await Given.OlderAdultAsync(caregiver);
        var family = await Given.FamilyMemberWithAccessAsync(caregiver, olderAdultId);
        var outsider = await Given.CaregiverAsync("asset-outsider");
        return new World(caregiver, olderAdultId, family, outsider);
    }

    private async Task<int> ExamAsync(Caregiver caregiver, int olderAdultId) =>
        (await Api.PostAsync("/medical-exams", new
        {
            olderAdultId, examType = "Perfil lipídico", category = "Laboratory",
            performedAt = DateTime.UtcNow.AddMinutes(-1).ToString("O"), resultSummary = "", status = "PendingResult"
        }, caregiver.Token)).ShouldBe(HttpStatusCode.Created).Id;

    private static object Asset(int olderAdultId, string storageUrl = PhotoUrl, string contentType = "image/webp") => new
    {
        olderAdultId, fileName = "perfil-lipidico.webp", storageUrl, contentType, assetType = "ExamImage",
        uploadedAt = "2020-01-01T00:00:00Z"
    };

    [Fact]
    public async Task EvidenceFlow_AssetThenEvidence_AndTheFamilyReadsItByExamIds()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;
        var examId = await ExamAsync(world.Caregiver, world.OlderAdultId);

        var asset = (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId), token))
            .ShouldBe(HttpStatusCode.Created);
        Assert.Equal(PhotoUrl, asset.Str("storageUrl"));
        Assert.Equal("ExamImage", asset.Str("assetType"));
        Assert.True(DateTime.Parse(asset.Str("uploadedAt")).ToUniversalTime() > DateTime.UtcNow.AddMinutes(-5));
        Assert.EndsWith($"/api/v1/clinical-assets/{asset.Id}", asset.Location?.ToString());

        var evidence = (await Api.PostAsync("/exam-evidences",
            new { examId, assetId = asset.Id, description = "Resultado del laboratorio." }, token))
            .ShouldBe(HttpStatusCode.Created);
        (await Api.PostAsync("/exam-evidences", new { examId, assetId = asset.Id }, token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.DuplicateEvidence);

        var byExams = (await Api.GetAsync($"/exam-evidences?examId={examId}&examId={UnknownId}", world.Family.Token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal(evidence.Id, Assert.Single(byExams.Items).GetProperty("id").GetInt32());
        Assert.Empty((await Api.GetAsync($"/exam-evidences?examId={examId}", world.Outsider.Token))
            .ShouldBe(HttpStatusCode.OK).Items);
        var assets = (await Api.GetAsync($"/clinical-assets?olderAdultId={world.OlderAdultId}&assetType=ExamImage",
            world.Family.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Single(assets.Items);

        var updated = (await Api.PutAsync($"/exam-evidences/{evidence.Id}",
            new { examId, assetId = asset.Id, description = "Entregado por el laboratorio." }, token))
            .ShouldBe(HttpStatusCode.OK);
        Assert.Equal("Entregado por el laboratorio.", updated.Str("description"));
    }

    [Fact]
    public async Task ClinicalAsset_WithAnUnsupportedType_Is415_AndANonCloudinaryUrlIs400()
    {
        var world = await GivenWorldAsync();
        var token = world.Caregiver.Token;

        (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId, contentType: "image/gif"), token))
            .ShouldBeProblem(HttpStatusCode.UnsupportedMediaType, Messages.UnsupportedFileType);
        (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId, "https://example.com/a.webp"), token))
            .ShouldBeValidationProblem("storageUrl", Messages.InvalidCloudinaryUrl);
        (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId, "data:image/png;base64,AAAA"), token))
            .ShouldBeValidationProblem("storageUrl", Messages.InvalidCloudinaryUrl);
    }

    [Fact]
    public async Task ClinicalAssetsAndEvidences_FamilyCannotWrite_AndOthersAreForbidden()
    {
        var world = await GivenWorldAsync();
        var examId = await ExamAsync(world.Caregiver, world.OlderAdultId);
        var assetId = (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId), world.Caregiver.Token))
            .ShouldBe(HttpStatusCode.Created).Id;

        (await Api.PostAsync("/clinical-assets", Asset(world.OlderAdultId), world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.PostAsync("/exam-evidences", new { examId, assetId }, world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.PostAsync("/exam-evidences", new { examId, assetId }, world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.GetAsync($"/clinical-assets?olderAdultId={world.OlderAdultId}", world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.GetAsync($"/clinical-assets/{assetId}", world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.GetAsync("/exam-evidences", world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);

        var otherOlderAdultId = await Given.OlderAdultAsync(world.Caregiver, "Rosa");
        var otherAssetId = (await Api.PostAsync("/clinical-assets", Asset(otherOlderAdultId), world.Caregiver.Token))
            .ShouldBe(HttpStatusCode.Created).Id;
        (await Api.PostAsync("/exam-evidences", new { examId, assetId = otherAssetId }, world.Caregiver.Token))
            .ShouldBeValidationProblem("assetId", Messages.EvidenceAssetNotFound);
        (await Api.PutAsync($"/clinical-assets/{assetId}", Asset(otherOlderAdultId), world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.AssetOlderAdultChangeNotAllowed);
    }

    [Fact]
    public async Task EmergencyReport_FamilyRecordsItGenerated_WithAnEmptyFileUrl_AndOnlyTheAuthorUpdatesIt()
    {
        var world = await GivenWorldAsync();

        // The frontend builds the PDF first and sends the whole entity, already Generated and without file.
        var report = (await Api.PostAsync("/emergency-reports", new
        {
            olderAdultId = world.OlderAdultId, generatedByUserId = 999, generatedAt = "2020-01-01T00:00:00Z",
            fileUrl = "", status = "Generated"
        }, world.Family.Token)).ShouldBe(HttpStatusCode.Created);
        Assert.Equal(world.Family.Account.UserId, report.Json.GetProperty("generatedByUserId").GetInt32());
        Assert.Equal("Generated", report.Str("status"));
        Assert.Equal("", report.Str("fileUrl"));
        Assert.True(DateTime.Parse(report.Str("generatedAt")).ToUniversalTime() > DateTime.UtcNow.AddMinutes(-5));

        (await Api.PostAsync("/emergency-reports",
                new { olderAdultId = world.OlderAdultId, fileUrl = (string?)null, status = "Failed" },
                world.Caregiver.Token))
            .ShouldBe(HttpStatusCode.Created);
        var list = (await Api.GetAsync($"/emergency-reports?olderAdultId={world.OlderAdultId}&status=Generated",
            world.Caregiver.Token)).ShouldBe(HttpStatusCode.OK);
        Assert.Equal(report.Id, Assert.Single(list.Items).GetProperty("id").GetInt32());

        (await Api.PutAsync($"/emergency-reports/{report.Id}",
                new { olderAdultId = world.OlderAdultId, fileUrl = "", status = "Failed" }, world.Family.Token))
            .ShouldBeProblem(HttpStatusCode.Conflict, Messages.EmergencyReportStatusTransitionNotAllowed);
        (await Api.PutAsync($"/emergency-reports/{report.Id}",
                new { olderAdultId = world.OlderAdultId, fileUrl = "", status = "Generated" }, world.Caregiver.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.PostAsync("/emergency-reports",
                new { olderAdultId = world.OlderAdultId, fileUrl = "", status = "Generated" }, world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
        (await Api.GetAsync($"/emergency-reports?olderAdultId={world.OlderAdultId}", world.Outsider.Token))
            .ShouldBeProblem(HttpStatusCode.Forbidden, Messages.AssetAccessForbidden);
    }
}
