namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Филиал фитнес-клуба
    /// </summary>
    public class Branch
    {
        /// <summary>
        /// Уникальный номер филиала
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// Название филиала
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Адрес филиала
        /// </summary>
        public string Address { get; set; } = string.Empty;

        /// <summary>
        /// Залы в этом филиале
        /// </summary>
        public virtual ICollection<Room> Rooms { get; set; } = new List<Room>();

        /// <summary>
        /// Клиенты, зарегистрированные в этом филиале
        /// </summary>
        public virtual ICollection<Client> Clients { get; set; } = new List<Client>();

        /// <summary>
        /// Абонементы этого филиала
        /// </summary>
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

        /// <summary>
        /// Расписание занятий в этом филиале
        /// </summary>
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}