using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    /// <summary>
    /// Настройка таблицы ролей
    /// </summary>
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // Имя таблицы в базе данных
            builder.ToTable("Roles");

            // Первичный ключ
            builder.HasKey(r => r.RoleId);

            // Настройка колонки Title
            builder.Property(r => r.Title)
                .HasMaxLength(30)      // Максимум 30 символов
                .IsRequired();          // Обязательное поле

            // Название роли должно быть уникальным
            builder.HasIndex(r => r.Title).IsUnique();

            // Начальные данные (роли по умолчанию)
            builder.HasData(
                new Role { RoleId = 1, Title = "Администратор" },
                new Role { RoleId = 2, Title = "Тренер" },
                new Role { RoleId = 3, Title = "Руководитель" }
            );
        }
    }
}