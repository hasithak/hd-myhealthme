using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Infrastructure.Persistence.Configurations;

public class LabReportConfiguration : IEntityTypeConfiguration<LabReport>
{
    public void Configure(EntityTypeBuilder<LabReport> builder)
    {
        builder.ToTable("LabReports");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FileName)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.PatientName)
            .HasMaxLength(150);

        builder.Property(x => x.LaboratoryName)
            .HasMaxLength(200);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(450);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.TestResults)
            .WithOne(x => x.LabReport)
            .HasForeignKey(x => x.LabReportId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
