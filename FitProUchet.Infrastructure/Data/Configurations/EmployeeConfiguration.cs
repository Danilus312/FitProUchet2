using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitProUchet.Infrastructure.Data.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.ToTable("Employees");

            builder.HasKey(e => e.EmployeeId);

            builder.Property(e => e.LastName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.FirstName)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.Phone)
                .HasMaxLength(11)
                .IsRequired();

            builder.Property(e => e.Email)
                .HasMaxLength(320)
                .IsRequired();

            builder.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsRequired();

            builder.HasIndex(e => e.Email).IsUnique();

            // Связь с ролью
            builder.HasOne(e => e.Role)
                .WithMany(r => r.Employees)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Игнорируем вычисляемое свойство FullName
            builder.Ignore(e => e.FullName);

            // Тестовый пользователь (пароль: admin123)
            builder.HasData(
                new Employee
                {
                    EmployeeId = 1,
                    LastName = "Админов",
                    FirstName = "Админ",
                    Phone = "79001234567",
                    Email = "admin@fitpro.ru",
                    // Хэш для пароля "admin123"
                    PasswordHash = "$2a$11$rK7VqFkZiYXqUBbKxmQH8OQPfFwVpqLPB5XkqGqJxQvVqJT5KK5Hy",
                    RoleId = 1
                }
            );
        }
    }
}