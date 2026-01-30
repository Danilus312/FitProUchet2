using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class ClientConfiguration : IEntityTypeConfiguration<Client>
    {
        public void Configure(EntityTypeBuilder<Client> builder)
        {
            builder.ToTable("Clients");

            builder.HasKey(c => c.ClientId);

            builder.Property(c => c.LastName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(c => c.MidName)
                .HasMaxLength(50);

            builder.Property(c => c.Phone)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(c => c.Email)
                .HasMaxLength(320)
                .IsRequired();

            builder.HasIndex(c => c.Email).IsUnique();

            builder.HasOne(c => c.Branch)
                .WithMany(b => b.Clients)
                .HasForeignKey(c => c.BranchId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(c => c.FullName);
        }
    }
}