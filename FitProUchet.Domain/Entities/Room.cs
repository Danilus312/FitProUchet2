namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Зал для занятий
    /// </summary>
    public class Room
    {
        /// <summary>
        /// Уникальный номер зала
        /// </summary>
        public int RoomId { get; set; }

        /// <summary>
        /// Номер филиала, в котором находится зал
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// Название зала (например, "Йога-А", "Силовой-Б")
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Вместимость зала (максимум человек)
        /// </summary>
        public int Capacity { get; set; }

        /// <summary>
        /// Филиал, в котором находится зал
        /// </summary>
        public virtual Branch Branch { get; set; } = null!;

        /// <summary>
        /// Занятия, проводимые в этом зале
        /// </summary>
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}