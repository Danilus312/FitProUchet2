using FitProUchet.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FitProUchet.Infrastructure.Data
{
    /// <summary>
    /// Контекст базы данных - связь между программой и SQL Server
    /// </summary>
    public class FitProDbContext : DbContext
    {
        /// <summary>
        /// Конструктор
        /// </summary>
        public FitProDbContext(DbContextOptions<FitProDbContext> options)
            : base(options)
        {
        }

        // Таблицы базы данных:

        /// <summary>
        /// Таблица ролей
        /// </summary>
        public DbSet<Role> Roles { get; set; }

        /// <summary>
        /// Таблица филиалов
        /// </summary>
        public DbSet<Branch> Branches { get; set; }

        /// <summary>
        /// Таблица залов
        /// </summary>
        public DbSet<Room> Rooms { get; set; }

        /// <summary>
        /// Таблица сотрудников
        /// </summary>
        public DbSet<Employee> Employees { get; set; }

        /// <summary>
        /// Таблица клиентов
        /// </summary>
        public DbSet<Client> Clients { get; set; }

        /// <summary>
        /// Таблица типов абонементов
        /// </summary>
        public DbSet<SubscriptionType> SubscriptionTypes { get; set; }

        /// <summary>
        /// Таблица абонементов
        /// </summary>
        public DbSet<Subscription> Subscriptions { get; set; }

        /// <summary>
        /// Таблица платежей
        /// </summary>
        public DbSet<Payment> Payments { get; set; }

        /// <summary>
        /// Таблица расписания
        /// </summary>
        public DbSet<Schedule> Schedules { get; set; }

        /// <summary>
        /// Таблица посещений
        /// </summary>
        public DbSet<Visit> Visits { get; set; }

        /// <summary>
        /// Настройка структуры таблиц
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Применяем все настройки из файлов конфигурации
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FitProDbContext).Assembly);
        }
    }
}