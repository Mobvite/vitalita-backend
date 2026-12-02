using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Vitalita.API.Monitoring.Domain.Model.Aggregates;
using Vitalita.API.Monitoring.Domain.Model.ValueObjects;
using Vitalita.API.Shared.Infrastructure.Persistence.EFC.Configuration.Converters;

namespace Vitalita.API.Monitoring.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>
///     Fluent API configuration of the Monitoring bounded context.
/// </summary>
/// <remarks>
///     Tables: <c>daily_reports</c>, <c>vital_signs</c>, <c>medications</c>, <c>medication_administrations</c>,
///     <c>medical_appointments</c>, <c>medical_exams</c> and <c>care_activities</c>. <c>older_adult_id</c>,
///     <c>medication_id</c> and <c>recorded_by_user_id</c> are stored by value only (no foreign keys, indexes only).
/// </remarks>
public static class ModelBuilderExtensions
{
    /// <summary>
    ///     Configures the Monitoring aggregates.
    /// </summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyMonitoringConfiguration(this ModelBuilder builder)
    {
        ConfigureDailyReport(builder.Entity<DailyReport>());
        ConfigureVitalSign(builder.Entity<VitalSign>());
        ConfigureMedication(builder.Entity<Medication>());
        ConfigureMedicationAdministration(builder.Entity<MedicationAdministration>());
        ConfigureMedicalAppointment(builder.Entity<MedicalAppointment>());
        ConfigureMedicalExam(builder.Entity<MedicalExam>());
        ConfigureCareActivity(builder.Entity<CareActivity>());
    }

    private static void ConfigureDailyReport(EntityTypeBuilder<DailyReport> entity)
    {
        entity.HasKey(report => report.Id);
        entity.Property(report => report.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(report => report.OlderAdultId).IsRequired();
        entity.HasIndex(report => report.OlderAdultId);
        entity.Property(report => report.RecordedByUserId).IsRequired();
        entity.Property(report => report.ReportDate).IsRequired();
        entity.Property(report => report.Mood)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(report => report.GeneralCondition)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(report => report.Observations)
            .HasMaxLength(MonitoringLimits.ObservationsMaxLength).IsRequired();
    }

    private static void ConfigureVitalSign(EntityTypeBuilder<VitalSign> entity)
    {
        entity.HasKey(sign => sign.Id);
        entity.Property(sign => sign.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(sign => sign.OlderAdultId).IsRequired();
        entity.HasIndex(sign => sign.OlderAdultId);
        entity.Property(sign => sign.Type)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(sign => sign.Value)
            .HasPrecision(MonitoringLimits.ValuePrecision, MonitoringLimits.ValueScale).IsRequired();
        entity.Property(sign => sign.SecondaryValue)
            .HasPrecision(MonitoringLimits.ValuePrecision, MonitoringLimits.ValueScale);
        entity.Property(sign => sign.Unit).HasMaxLength(MonitoringLimits.UnitMaxLength).IsRequired();
        entity.Property(sign => sign.MeasuredAt).IsRequired();
    }

    private static void ConfigureMedication(EntityTypeBuilder<Medication> entity)
    {
        entity.HasKey(medication => medication.Id);
        entity.Property(medication => medication.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(medication => medication.OlderAdultId).IsRequired();
        entity.HasIndex(medication => medication.OlderAdultId);
        entity.Property(medication => medication.Name)
            .HasMaxLength(MonitoringLimits.MedicationNameMaxLength).IsRequired();
        entity.Property(medication => medication.Dosage).HasMaxLength(MonitoringLimits.DosageMaxLength).IsRequired();
        entity.Property(medication => medication.Frequency)
            .HasMaxLength(MonitoringLimits.FrequencyMaxLength).IsRequired();
        entity.Property(medication => medication.ScheduleTimes)
            .HasConversion(new StringListJsonConverter(), StringListJsonConverter.Comparer)
            .HasColumnType("json")
            .IsRequired();
        entity.Property(medication => medication.Instructions)
            .HasMaxLength(MonitoringLimits.InstructionsMaxLength).IsRequired();
        entity.Property(medication => medication.Active).IsRequired();
    }

    private static void ConfigureMedicationAdministration(EntityTypeBuilder<MedicationAdministration> entity)
    {
        entity.HasKey(administration => administration.Id);
        entity.Property(administration => administration.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(administration => administration.OlderAdultId).IsRequired();
        entity.HasIndex(administration => administration.OlderAdultId);
        entity.Property(administration => administration.MedicationId).IsRequired();
        entity.HasIndex(administration => new { administration.MedicationId, administration.ScheduledTime });
        entity.Property(administration => administration.RecordedByUserId).IsRequired();
        entity.Property(administration => administration.ScheduledTime)
            .HasMaxLength(MonitoringLimits.TimeLength).IsRequired();
        entity.Property(administration => administration.AdministeredAt).IsRequired();
        entity.Property(administration => administration.DosageGiven)
            .HasMaxLength(MonitoringLimits.DosageMaxLength).IsRequired();
        entity.Property(administration => administration.Status)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Ignore(administration => administration.AdministeredOn);
    }

    private static void ConfigureMedicalAppointment(EntityTypeBuilder<MedicalAppointment> entity)
    {
        entity.HasKey(appointment => appointment.Id);
        entity.Property(appointment => appointment.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(appointment => appointment.OlderAdultId).IsRequired();
        entity.HasIndex(appointment => appointment.OlderAdultId);
        entity.Property(appointment => appointment.Specialty)
            .HasMaxLength(MonitoringLimits.SpecialtyMaxLength).IsRequired();
        entity.Property(appointment => appointment.DoctorName)
            .HasMaxLength(MonitoringLimits.DoctorNameMaxLength).IsRequired();
        entity.Property(appointment => appointment.Location)
            .HasMaxLength(MonitoringLimits.LocationMaxLength).IsRequired();
        entity.Property(appointment => appointment.ScheduledAt).IsRequired();
        entity.Property(appointment => appointment.Status)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(appointment => appointment.Result)
            .HasMaxLength(MonitoringLimits.ResultMaxLength).IsRequired();
        entity.Property(appointment => appointment.Observations)
            .HasMaxLength(MonitoringLimits.ObservationsMaxLength).IsRequired();
    }

    private static void ConfigureMedicalExam(EntityTypeBuilder<MedicalExam> entity)
    {
        entity.HasKey(exam => exam.Id);
        entity.Property(exam => exam.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(exam => exam.OlderAdultId).IsRequired();
        entity.HasIndex(exam => exam.OlderAdultId);
        entity.Property(exam => exam.ExamType).HasMaxLength(MonitoringLimits.ExamTypeMaxLength).IsRequired();
        entity.Property(exam => exam.Category)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(exam => exam.PerformedAt).IsRequired();
        entity.Property(exam => exam.ResultSummary).HasMaxLength(MonitoringLimits.ResultMaxLength).IsRequired();
        entity.Property(exam => exam.Status)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
    }

    private static void ConfigureCareActivity(EntityTypeBuilder<CareActivity> entity)
    {
        entity.HasKey(activity => activity.Id);
        entity.Property(activity => activity.Id).IsRequired().ValueGeneratedOnAdd();
        entity.Property(activity => activity.OlderAdultId).IsRequired();
        entity.HasIndex(activity => activity.OlderAdultId);
        entity.Property(activity => activity.RecordedByUserId).IsRequired();
        entity.Property(activity => activity.ActivityType)
            .HasConversion<string>().HasMaxLength(MonitoringLimits.EnumMaxLength).IsRequired();
        entity.Property(activity => activity.Description)
            .HasMaxLength(MonitoringLimits.DescriptionMaxLength).IsRequired();
        entity.Property(activity => activity.PerformedAt).IsRequired();
        entity.Property(activity => activity.Completed).IsRequired();
    }
}
