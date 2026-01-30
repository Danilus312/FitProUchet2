using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace FitProUchet.WPF.Services
{
    // ==========================================
    // 1. ОПИСАНИЕ ДАННЫХ (DTO)
    // ==========================================

    // Авторизация
    public class LoginDto
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
    }

    public class LoginResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string Token { get; set; } = "";
        public string Role { get; set; } = "";
        public string FullName { get; set; } = "";
    }

    // Клиенты
    public class ClientDto
    {
        public int ClientId { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public string BranchName { get; set; } = "";
        public string? ActiveSubscription { get; set; }
        public DateTime? SubscriptionEndDate { get; set; }
        public string Status { get; set; } = "";
    }

    public class CreateClientDto
    {
        public string LastName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string? MidName { get; set; }
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public DateTime BirthDate { get; set; }
        public int BranchId { get; set; }
    }

    // Сотрудники (Тренеры)
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
    }

    // Расписание
    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public string Title { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string TrainerName { get; set; } = "";
        public string RoomName { get; set; } = "";
        public int Capacity { get; set; }

        // Удобное свойство для отображения времени в таблице
        public string TimeRange => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
    }

    // Оплаты
    public class PaymentDto
    {
        public long PaymentId { get; set; }
        public string ClientName { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PayDate { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string SubscriptionType { get; set; } = "";
    }

    // Статистика для Главной страницы
    public class DashboardStatsDto
    {
        public int ActiveSubscriptions { get; set; }
        public int VisitsToday { get; set; }
        public decimal RevenueToday { get; set; }
        public int ExpiringSoon { get; set; }
    }

    // Данные для Отчетов
    public class RevenueReportDto
    {
        public string Period { get; set; } = "";
        public int PaymentsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }

    // Филиалы (если нужно для выпадающих списков)
    public class BranchDto
    {
        public int BranchId { get; set; }
        public string Name { get; set; } = "";
    }


    // ==========================================
    // 2. СЕРВИС РАБОТЫ С API
    // ==========================================
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private string? _token;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public ApiService()
        {
            // Настройка для обхода ошибки 502 и проблем с SSL
            var handler = new HttpClientHandler
            {
                UseProxy = false,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            _httpClient = new HttpClient(handler)
            {
                // ПОРТ 5219 (как у вас настроено)
                BaseAddress = new Uri("http://localhost:5219/api/")
            };
        }

        // Управление токеном
        public void SetToken(string token)
        {
            _token = token;
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public void ClearToken()
        {
            _token = null;
            _httpClient.DefaultRequestHeaders.Authorization = null;
        }

        // ------------------------------------
        // АВТОРИЗАЦИЯ
        // ------------------------------------
        public async Task<LoginResultDto?> LoginAsync(string email, string password)
        {
            try
            {
                var loginDto = new LoginDto { Email = email, Password = password };

                var response = await _httpClient.PostAsJsonAsync("auth/login", loginDto);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    try
                    {
                        var errorResult = JsonSerializer.Deserialize<LoginResultDto>(content, _jsonOptions);
                        if (errorResult != null) return errorResult;
                    }
                    catch
                    {
                        return new LoginResultDto
                        {
                            Success = false,
                            Message = $"Ошибка сервера {response.StatusCode}. Текст: {content}"
                        };
                    }
                }

                if (string.IsNullOrWhiteSpace(content))
                    return new LoginResultDto { Success = false, Message = "Сервер вернул пустой ответ." };

                return JsonSerializer.Deserialize<LoginResultDto>(content, _jsonOptions);
            }
            catch (Exception ex)
            {
                return new LoginResultDto
                {
                    Success = false,
                    Message = $"Сбой подключения: {ex.Message}"
                };
            }
        }

        // ------------------------------------
        // ГЛАВНАЯ СТРАНИЦА (Дашборд)
        // ------------------------------------
        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("dashboard");
                if (!response.IsSuccessStatusCode) return new DashboardStatsDto();

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<DashboardStatsDto>(content, _jsonOptions) ?? new DashboardStatsDto();
            }
            catch
            {
                return new DashboardStatsDto();
            }
        }

        // ------------------------------------
        // КЛИЕНТЫ
        // ------------------------------------
        public async Task<List<ClientDto>> GetClientsAsync()
        {
            return await GetListInternal<ClientDto>("clients");
        }

        public async Task<(bool Success, string Message)> CreateClientAsync(CreateClientDto dto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("clients", dto);

                if (response.IsSuccessStatusCode)
                    return (true, "Клиент успешно создан");

                var content = await response.Content.ReadAsStringAsync();
                return (false, content);
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
        public async Task<List<BranchDto>> GetBranchesAsync()
        {
            return await GetListInternal<BranchDto>("dictionaries/branches");
        }
        // ------------------------------------
        // ТРЕНЕРЫ (СОТРУДНИКИ)
        // ------------------------------------
        public async Task<List<EmployeeDto>> GetEmployeesAsync()
        {
            // Здесь URL "employees" должен совпадать с названием контроллера [Route("api/[controller]")]
            return await GetListInternal<EmployeeDto>("employees");
        }
        public async Task<List<EmployeeDto>> GetTrainersAsync()
        {
            // Получаем всех сотрудников
            var allEmployees = await GetEmployeesAsync();

            // Фильтруем, оставляя только тех, у кого роль "Тренер"
            // (Проверка на null на случай, если список пустой)
            if (allEmployees == null) return new List<EmployeeDto>();

            return allEmployees.Where(e => e.Role == "Тренер").ToList();
        }
        // ------------------------------------
        // РАСПИСАНИЕ
        // ------------------------------------
        public async Task<List<ScheduleDto>> GetSchedulesAsync()
        {
            return await GetListInternal<ScheduleDto>("schedules");
        }

        // ------------------------------------
        // ОПЛАТЫ
        // ------------------------------------
        public async Task<List<PaymentDto>> GetPaymentsAsync()
        {
            return await GetListInternal<PaymentDto>("payments");
        }

        // ------------------------------------
        // ОТЧЕТЫ
        // ------------------------------------
        public async Task<List<RevenueReportDto>> GetRevenueReportAsync()
        {
            return await GetListInternal<RevenueReportDto>("reports/revenue");
        }

        // ------------------------------------
        // ВСПОМОГАТЕЛЬНЫЙ МЕТОД (Чтобы не писать try-catch 10 раз)
        // ------------------------------------
        private async Task<List<T>> GetListInternal<T>(string url)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);

                // Если ошибка (например 404 или 500), возвращаем пустой список, чтобы программа не упала
                if (!response.IsSuccessStatusCode)
                    return new List<T>();

                var content = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<List<T>>(content, _jsonOptions) ?? new List<T>();
            }
            catch
            {
                // Если нет интернета или API упал
                return new List<T>();
            }
        }
    }
}