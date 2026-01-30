using FitProUchet.Application.DTOs.Client;

namespace FitProUchet.Application.Services.Interfaces
{
    /// <summary>
    /// Сервис для работы с клиентами
    /// </summary>
    public interface IClientService
    {
        /// <summary>
        /// Получить всех клиентов
        /// </summary>
        Task<List<ClientDto>> GetAllClientsAsync();

        /// <summary>
        /// Получить клиента по ID
        /// </summary>
        Task<ClientDto?> GetClientByIdAsync(int id);

        /// <summary>
        /// Создать нового клиента
        /// </summary>
        Task<ClientDto> CreateClientAsync(CreateClientDto dto);

        /// <summary>
        /// Обновить клиента
        /// </summary>
        Task<ClientDto?> UpdateClientAsync(int id, CreateClientDto dto);

        /// <summary>
        /// Удалить клиента
        /// </summary>
        Task<bool> DeleteClientAsync(int id);

        /// <summary>
        /// Поиск клиентов
        /// </summary>
        Task<List<ClientDto>> SearchClientsAsync(string searchTerm);
    }
}