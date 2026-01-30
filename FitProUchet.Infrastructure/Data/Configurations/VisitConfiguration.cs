using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class VisitConfiguration : IEntityTypeConfiguration<Visit>
    {
        public void Configure(EntityTypeBuilder<Visit> builder)
        {
            builder.ToTable("Visits");

            builder.HasKey(v => v.VisitId);

            builder.Property(v => v.VisitDate).IsRequired();

            builder.Property(v => v.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne(v => v.Client)
                .WithMany(c => c.Visits)
                .HasForeignKey(v => v.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(v => v.Schedule)
                .WithMany(s => s.Visits)
                .HasForeignKey(v => v.ScheduleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}