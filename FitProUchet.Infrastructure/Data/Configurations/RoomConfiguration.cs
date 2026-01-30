using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class RoomConfiguration : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");

            builder.HasKey(r => r.RoomId);

            builder.Property(r => r.Title)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(r => r.Capacity)
                .IsRequired();

            // Связь: один филиал имеет много залов
            builder.HasOne(r => r.Branch)
                .WithMany(b => b.Rooms)
                .HasForeignKey(r => r.BranchId)
                .OnDelete(DeleteBehavior.Cascade);

            // Начальные данные
            builder.HasData(
                new Room { RoomId = 1, BranchId = 1, Title = "Йога-А", Capacity = 20 },
                new Room { RoomId = 2, BranchId = 1, Title = "Силовой-Б", Capacity = 15 },
                new Room { RoomId = 3, BranchId = 2, Title = "Йога-А", Capacity = 25 }
            );
        }
    }
}