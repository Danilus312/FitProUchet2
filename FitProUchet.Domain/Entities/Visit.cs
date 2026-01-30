using FitProUchet.Domain.Enums;

namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Запись о посещении занятия
    /// </summary>
    public class Visit
    {
        /// <summary>
        /// Уникальный номер записи
        /// </summary>
        public long VisitId { get; set; }

        /// <summary>
        /// Номер клиента
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Номер занятия
        /// </summary>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Дата и время посещения
        /// </summary>
        public DateTime VisitDate { get; set; }

        /// <summary>
        /// Статус посещения
        /// </summary>
        public VisitStatus Status { get; set; }

        /// <summary>
        /// Клиент
        /// </summary>
        public virtual Client Client { get; set; } = null!;

        /// <summary>
        /// Занятие
        /// </summary>
        public virtual Schedule Schedule { get; set; } = null!;
    }
}