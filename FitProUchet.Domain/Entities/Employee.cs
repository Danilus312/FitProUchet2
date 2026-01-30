namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Сотрудник (администратор, тренер, руководитель)
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Уникальный номер сотрудника
        /// </summary>
        public int EmployeeId { get; set; }

        /// <summary>
        /// Фамилия
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Имя
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Телефон (формат: 79001234567)
        /// </summary>
        public string Phone { get; set; } = string.Empty;

        /// <summary>
        /// Email (используется для входа в систему)
        /// </summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// Хэш пароля (зашифрованный пароль)
        /// </summary>
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// Номер роли
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Роль сотрудника
        /// </summary>
        public virtual Role Role { get; set; } = null!;

        /// <summary>
        /// Занятия, которые проводит этот тренер
        /// </summary>
        public virtual ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

        /// <summary>
        /// Полное имя (Фамилия Имя)
        /// </summary>
        public string FullName => $"{LastName} {FirstName}";
    }
}