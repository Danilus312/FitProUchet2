using System.ComponentModel.DataAnnotations;

namespace FitProUchet.Application.DTOs.Client
{
    /// <summary>
    /// Информация о клиенте (для отображения)
    /// </summary>
    public class ClientDto
    {
        public int ClientId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime BirthDate { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string? ActiveSubscription { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    /// <summary>
    /// Данные для создания/редактирования клиента
    /// </summary>
    public class CreateClientDto
    {
        [Required(ErrorMessage = "Фамилия обязательна")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "От 2 до 50 символов")]
        [RegularExpression(@"^[а-яёА-ЯЁ]+$", ErrorMessage = "Только кириллица")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "От 2 до 50 символов")]
        [RegularExpression(@"^[а-яёА-ЯЁ]+$", ErrorMessage = "Только кириллица")]
        public string FirstName { get; set; } = string.Empty;

        [StringLength(50, MinimumLength = 2, ErrorMessage = "От 2 до 50 символов")]
        [RegularExpression(@"^[а-яёА-ЯЁ]+$", ErrorMessage = "Только кириллица")]
        public string? MidName { get; set; }

        [Required(ErrorMessage = "Телефон обязателен")]
        [RegularExpression(@"^7\d{10}$", ErrorMessage = "Формат: 7XXXXXXXXXX")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email обязателен")]
        [EmailAddress(ErrorMessage = "Некорректный email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Дата рождения обязательна")]
        public DateTime BirthDate { get; set; }

        [Required(ErrorMessage = "Филиал обязателен")]
        public int BranchId { get; set; }
    }
}