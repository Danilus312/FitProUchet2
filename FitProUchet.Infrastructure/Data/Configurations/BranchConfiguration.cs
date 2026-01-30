using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches");

            builder.HasKey(b => b.BranchId);

            builder.Property(b => b.Name)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(b => b.Address)
                .HasMaxLength(255)
                .IsRequired();

            builder.HasIndex(b => b.Name).IsUnique();

            // Начальные данные
            builder.HasData(
                new Branch { BranchId = 1, Name = "Центральный", Address = "ул. Ленина, 1" },
                new Branch { BranchId = 2, Name = "Северный", Address = "ул. Мира, 25" }
            );
        }
    }
}