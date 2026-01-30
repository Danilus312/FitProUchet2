namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Платёж за абонемент
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Уникальный номер платежа
        /// </summary>
        public long PaymentId { get; set; }

        /// <summary>
        /// Номер абонемента
        /// </summary>
        public int SubscriptionId { get; set; }

        /// <summary>
        /// Сумма платежа
        /// </summary>
        public decimal Amount { get; set; }

        /// <summary>
        /// Дата и время платежа
        /// </summary>
        public DateTime PayDate { get; set; }

        /// <summary>
        /// Способ оплаты (Наличные, Карта, СБП)
        /// </summary>
        public string PaymentMethod { get; set; } = string.Empty;

        /// <summary>
        /// Абонемент
        /// </summary>
        public virtual Subscription Subscription { get; set; } = null!;
    }
}