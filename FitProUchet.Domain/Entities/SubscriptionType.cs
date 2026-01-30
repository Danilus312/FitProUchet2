namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Тип абонемента (Разовый, Месячный, Годовой и т.д.)
    /// </summary>
    public class SubscriptionType
    {
        /// <summary>
        /// Уникальный номер типа
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// Название типа абонемента
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Лимит посещений (null = безлимит)
        /// </summary>
        public int? VisitsLimit { get; set; }

        /// <summary>
        /// Срок действия в днях
        /// </summary>
        public int DaysValid { get; set; }

        /// <summary>
        /// Цена в рублях
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Признак активности (можно ли продавать)
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Абонементы этого типа
        /// </summary>
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}