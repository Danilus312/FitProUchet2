using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class SubscriptionTypeConfiguration : IEntityTypeConfiguration<SubscriptionType>
    {
        public void Configure(EntityTypeBuilder<SubscriptionType> builder)
        {
            builder.ToTable("SubscriptionTypes");

            builder.HasKey(t => t.TypeId);

            builder.Property(t => t.Title)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(t => t.Price)
                .HasColumnType("money")
                .IsRequired();

            builder.HasIndex(t => t.Title).IsUnique();

            // Начальные данные
            builder.HasData(
                new SubscriptionType
                {
                    TypeId = 1,
                    Title = "Разовое посещение",
                    VisitsLimit = 1,
                    DaysValid = 1,
                    Price = 500
                },
                new SubscriptionType
                {
                    TypeId = 2,
                    Title = "Месячный",
                    VisitsLimit = null,  // безлимит
                    DaysValid = 30,
                    Price = 3000
                },
                new SubscriptionType
                {
                    TypeId = 3,
                    Title = "Годовой",
                    VisitsLimit = null,
                    DaysValid = 365,
                    Price = 25000
                }
            );
        }
    }
}