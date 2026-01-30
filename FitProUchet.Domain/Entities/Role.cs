namespace FitProUchet.Domain.Entities
{
    /// <summary>
    /// Роль пользователя (Администратор, Тренер, Руководитель)
    /// </summary>
    public class Role
    {
        /// <summary>
        /// Уникальный номер роли
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Название роли
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Список сотрудников с этой ролью
        /// </summary>
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}