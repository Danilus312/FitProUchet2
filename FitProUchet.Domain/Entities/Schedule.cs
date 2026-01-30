namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Занятие в расписании
    /// </summary>
    public class Schedule
    {
        /// <summary>
        /// Уникальный номер занятия
        /// </summary>
        public int ScheduleId { get; set; }

        /// <summary>
        /// Название занятия (Йога, Пилатес и т.д.)
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Номер тренера
        /// </summary>
        public int TrainerId { get; set; }

        /// <summary>
        /// Номер зала
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// Номер филиала
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// Дата и время начала
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// Дата и время окончания
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Максимальное количество участников
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Тренер
        /// </summary>
        public virtual Employee Trainer { get; set; } = null!;

        /// <summary>
        /// Зал
        /// </summary>
        public virtual Room Room { get; set; } = null!;

        /// <summary>
        /// Филиал
        /// </summary>
        public virtual Branch Branch { get; set; } = null!;

        /// <summary>
        /// Записи на занятие
        /// </summary>
        public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();
    }
}