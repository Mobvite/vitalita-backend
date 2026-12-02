using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.Exceptions;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;
using Vitalita.API.Tests.AssetManagement.Fakes;

namespace Vitalita.API.Tests.AssetManagement.Domain.Model;

/// <summary>
///     Rules of the stored files, evidences and emergency reports.
/// </summary>
public class AssetManagementDomainTests
{
    private static readonly DateTime Now = AssetWorld.Now;

    [Theory]
    [InlineData("https://res.cloudinary.com/g195urb0/image/upload/v1/vitalita/evidences/a.webp", true)]
    [InlineData("https://RES.CLOUDINARY.COM/demo/raw/upload/report.pdf", true)]
    [InlineData("http://res.cloudinary.com/demo/image/upload/a.jpg", false)]
    [InlineData("https://res.cloudinary.com.evil.example/a.jpg", false)]
    [InlineData("https://example.com/a.jpg", false)]
    [InlineData("https://user@res.cloudinary.com/a.jpg", false)]
    [InlineData("https://res.cloudinary.com/", false)]
    [InlineData("data:image/png;base64,AAAA", false)]
    [InlineData("", false)]
    public void StoredFile_OnlyAcceptsHttpsCloudinaryUrls(string url, bool expected)
    {
        Assert.Equal(expected, StoredFile.IsCloudinaryUrl(url));
    }

    [Fact]
    public void ClinicalAsset_KeepsTheServerData_AndNormalizesTheContentType()
    {
        var asset = new ClinicalAsset(1, 7, AssetWorld.Photo(contentType: " Image/JPEG "), Now);

        Assert.Equal("hemograma.jpg", asset.FileName);
        Assert.Equal("image/jpeg", asset.ContentType);
        Assert.Equal(7, asset.UploadedByUserId);
        Assert.Equal(Now, asset.UploadedAt);
    }

    [Fact]
    public void ClinicalAsset_RejectsOtherTypesAndUrls_AndKeepsItsOlderAdult()
    {
        Assert.Throws<UnsupportedContentTypeException>(() =>
            new ClinicalAsset(1, 7, AssetWorld.Photo(contentType: "image/gif"), Now));
        Assert.Throws<InvalidStorageUrlException>(() =>
            new ClinicalAsset(1, 7, AssetWorld.Photo("https://example.com/a.jpg"), Now));

        var asset = new ClinicalAsset(1, 7, AssetWorld.Photo(), Now);
        Assert.Throws<OlderAdultChangeNotAllowedException>(() => asset.Update(2, AssetWorld.Photo()));
        asset.Update(1, AssetWorld.Photo(contentType: "application/pdf") with { AssetType = AssetType.ClinicalDocument });
        Assert.Equal(AssetType.ClinicalDocument, asset.AssetType);
        Assert.Equal(Now, asset.UploadedAt);
    }

    [Fact]
    public void ExamEvidence_OnlyChangesItsDescription()
    {
        var evidence = new ExamEvidence(100, 5, 1, " Resultado del laboratorio. ");

        Assert.Equal("Resultado del laboratorio.", evidence.Description);
        Assert.Throws<EvidenceLinkChangeNotAllowedException>(() => evidence.Update(101, 5, "x"));
        Assert.Throws<EvidenceLinkChangeNotAllowedException>(() => evidence.Update(100, 6, "x"));
        evidence.Update(100, 5, null);
        Assert.Equal(string.Empty, evidence.Description);
    }

    [Theory]
    [InlineData(EmergencyReportStatus.Generated, "")]
    [InlineData(EmergencyReportStatus.Failed, null)]
    [InlineData(EmergencyReportStatus.Pending, "   ")]
    public void EmergencyReport_IsCreatedInAnyStatus_AndAnEmptyFileUrlMeansNoFile(EmergencyReportStatus status,
        string? fileUrl)
    {
        var report = new EmergencyReport(1, 10, status, fileUrl, Now);

        Assert.Equal(status, report.Status);
        Assert.Equal(string.Empty, report.FileUrl);
        Assert.Equal(Now, report.GeneratedAt);
        Assert.Equal(10, report.GeneratedByUserId);
    }

    [Fact]
    public void EmergencyReport_FinalStatusesApplyOnUpdate_AndTheFileUrlMustBeCloudinary()
    {
        Assert.Throws<InvalidStorageUrlException>(() =>
            new EmergencyReport(1, 10, EmergencyReportStatus.Generated, "https://example.com/r.pdf", Now));

        var pending = new EmergencyReport(1, 10, EmergencyReportStatus.Pending, null, Now);
        pending.Update(1, EmergencyReportStatus.Generated, AssetWorld.Url);
        Assert.Equal(AssetWorld.Url, pending.FileUrl);
        pending.Update(1, EmergencyReportStatus.Generated, "");
        Assert.Throws<EmergencyReportStatusTransitionNotAllowedException>(() =>
            pending.Update(1, EmergencyReportStatus.Failed, ""));
        Assert.Throws<OlderAdultChangeNotAllowedException>(() =>
            pending.Update(2, EmergencyReportStatus.Generated, ""));
    }
}
