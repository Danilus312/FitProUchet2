using FitProUchet.Domain.Enums;

namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Абонемент клиента
    /// </summary>
    public class Subscription
    {
        /// <summary>
        /// Уникальный номер абонемента
        /// </summary>
        public int SubscriptionId { get; set; }

        /// <summary>
        /// Номер клиента
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Номер типа абонемента
        /// </summary>
        public int TypeId { get; set; }

        /// <summary>
        /// Номер филиала, где действует абонемент
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// Дата начала действия
        /// </summary>
        public DateTime StartDate { get; set; }

        /// <summary>
        /// Дата окончания действия
        /// </summary>
        public DateTime EndDate { get; set; }

        /// <summary>
        /// Статус абонемента
        /// </summary>
        public SubscriptionStatus Status { get; set; }

        /// <summary>
        /// Клиент
        /// </summary>
        public virtual Client Client { get; set; } = null!;

        /// <summary>
        /// Тип абонемента
        /// </summary>
        public virtual SubscriptionType SubscriptionType { get; set; } = null!;

        /// <summary>
        /// Филиал
        /// </summary>
        public virtual Branch Branch { get; set; } = null!;

        /// <summary>
        /// Платежи по абонементу
        /// </summary>
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}