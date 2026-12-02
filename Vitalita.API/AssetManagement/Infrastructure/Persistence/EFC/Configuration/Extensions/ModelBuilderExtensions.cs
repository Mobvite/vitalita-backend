using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitalita.API.AssetManagement.Domain.Model.Aggregates;
using Vitalita.API.AssetManagement.Domain.Model.ValueObjects;

namespace Vitalita.API.AssetManagement.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Fluent API configuration of the Asset Management bounded context.
/// </summary>
/// <remarks>
///     Tables: <c>clinical_assets</c>, <c>exam_evidences</c> and <c>emergency_reports</c>. Identifiers of other
///     contexts (<c>older_adult_id</c>, <c>exam_id</c> and the user columns) are stored by value only (no foreign keys).
///     <c>exam_evidences</c> has a unique index on <c>(exam_id, asset_id)</c>.
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Configures the Asset Management aggregates.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyAssetManagementConfiguration(this ModelBuilder builder)
    {
        ConfigureClinicalAsset(builder.Entity<ClinicalAsset>());
        ConfigureExamEvidence(builder.Entity<ExamEvidence>());
        ConfigureEmergencyReport(builder.Entity<EmergencyReport>());
    }

    private static void ConfigureClinicalAsset(EntityTypeBuilder<ClinicalAsset> entity)
    {
        entity.HasKey(asset => asset.Id);
        entity.Property(asset => asset.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(asset => asset.OlderAdultId).IsRequired();
        entity.HasIndex(asset => asset.OlderAdultId);
        entity.Property(asset => asset.UploadedByUserId).IsRequired();
        entity.Property(asset => asset.FileName).HasMaxLength(AssetManagementLimits.FileNameMaxLength).IsRequired();
        entity.Property(asset => asset.StorageUrl).HasMaxLength(AssetManagementLimits.UrlMaxLength).IsRequired();
        entity.Property(asset => asset.ContentType)
            .HasMaxLength(AssetManagementLimits.ContentTypeMaxLength).IsRequired();
        entity.Property(asset => asset.AssetType)
            .HasConversion<string>().HasMaxLength(AssetManagementLimits.EnumMaxLength).IsRequired();
        entity.Property(asset => asset.UploadedAt).IsRequired();
    }

    private static void ConfigureExamEvidence(EntityTypeBuilder<ExamEvidence> entity)
    {
        entity.HasKey(evidence => evidence.Id);
        entity.Property(evidence => evidence.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(evidence => evidence.ExamId).IsRequired();
        entity.Property(evidence => evidence.AssetId).IsRequired();
        entity.HasIndex(evidence => new { evidence.ExamId, evidence.AssetId }).IsUnique();
        entity.Property(evidence => evidence.OlderAdultId).IsRequired();
        entity.HasIndex(evidence => evidence.OlderAdultId);
        entity.Property(evidence => evidence.Description)
            .HasMaxLength(AssetManagementLimits.DescriptionMaxLength).IsRequired();
    }

    private static void ConfigureEmergencyReport(EntityTypeBuilder<EmergencyReport> entity)
    {
        entity.HasKey(report => report.Id);
        entity.Property(report => report.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(report => report.OlderAdultId).IsRequired();
        entity.HasIndex(report => report.OlderAdultId);
        entity.Property(report => report.GeneratedByUserId).IsRequired();
        entity.Property(report => report.GeneratedAt).IsRequired();
        entity.Property(report => report.FileUrl).HasMaxLength(AssetManagementLimits.UrlMaxLength).IsRequired();
        entity.Property(report => report.Status)
            .HasConversion<string>().HasMaxLength(AssetManagementLimits.EnumMaxLength).IsRequired();
    }
}
