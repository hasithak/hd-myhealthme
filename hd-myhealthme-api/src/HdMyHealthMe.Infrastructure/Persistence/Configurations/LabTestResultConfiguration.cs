using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using HdMyHealthMe.Domain.Entities;

namespace HdMyHealthMe.Infrastructure.Persistence.Configurations;

public class LabTestResultConfiguration : IEntityTypeConfiguration<LabTestResult>
{
    public void Configure(EntityTypeBuilder<LabTestResult> builder)
    {
        builder.ToTable("LabTestResults");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TestName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Value)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Unit)
            .HasMaxLength(50);

        builder.Property(x => x.Flag)
            .HasMaxLength(50);

        builder.Property(x => x.ReferenceRange)
            .HasMaxLength(150);

        builder.Property(x => x.Comments)
            .HasMaxLength(1000);
    }
}
