namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Клиент фитнес-клуба
    /// </summary>
    public class Client
    {
        /// <summary>
        /// Уникальный номер клиента
        /// </summary>
        public int ClientId { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Отчество (необязательно)
        /// </summary>
        public string? MidName { get; set; }

        /// <summary>
        /// Телефон
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Email
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Дата рождения
        /// </summary>
        public DateTime BirthDate { get; set; }

        /// <summary>
        /// Номер филиала регистрации
        /// </summary>
        public int BranchId { get; set; }

        /// <summary>
        /// Филиал регистрации
        /// </summary>
        public virtual Branch Branch { get; set; } = null!;

        /// <summary>
        /// Абонементы клиента
        /// </summary>
        public virtual ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();

        /// <summary>
        /// Посещения клиента
        /// </summary>
        public virtual ICollection<Visit> Visits { get; set; } = new List<Visit>();

        /// <summary>
        /// Полное имя (ФИО)
        /// </summary>
        public string FullName => string.IsNullOrEmpty(MidName)
            ? $"{LastName} {FirstName}"
            : $"{LastName} {FirstName} {MidName}";
    }
}