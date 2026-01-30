using FitProUchet.Application.DTOs.Client;
using FitProUchet.Application.Services.Interfaces;
using FitProUchet.Domain.Entities;
using FitProUchet.Domain.Enums;
using FitProUchet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FitProUchet.Application.Services.Implementations
{
    /// <summary>
    /// Реализация сервиса клиентов
    /// </summary>
    public class ClientService : IClientService
    {
        private readonly FitProDbContext _context;

        public ClientService(FitProDbContext context)
        {
            _context = context;
        }

        public async Task<List<ClientDto>> GetAllClientsAsync()
        {
            var clients = await _context.Clients
                .Include(c => c.Branch)
                .Include(c => c.Subscriptions)
                    .ThenInclude(s => s.SubscriptionType)
                .ToListAsync();

            return clients.Select(MapToDto).ToList();
        }

        public async Task<ClientDto?> GetClientByIdAsync(int id)
        {
            var client = await _context.Clients
                .Include(c => c.Branch)
                .Include(c => c.Subscriptions)
                    .ThenInclude(s => s.SubscriptionType)
                .FirstOrDefaultAsync(c => c.ClientId == id);

            return client == null ? null : MapToDto(client);
        }

        public async Task<ClientDto> CreateClientAsync(CreateClientDto dto)
        {
            // Проверяем, что email уникален
            var exists = await _context.Clients.AnyAsync(c => c.Email == dto.Email);
            if (exists)
            {
                throw new InvalidOperationException("Клиент с таким email уже существует");
            }

            var client = new Client
            {
                LastName = dto.LastName,
                FirstName = dto.FirstName,
                MidName = dto.MidName,
                Phone = dto.Phone,
                Email = dto.Email,
                BirthDate = dto.BirthDate,
                BranchId = dto.BranchId
            };

            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            // Загружаем связанные данные
            await _context.Entry(client).Reference(c => c.Branch).LoadAsync();

            return MapToDto(client);
        }

        public async Task<ClientDto?> UpdateClientAsync(int id, CreateClientDto dto)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return null;

            // Проверяем уникальность email
            var exists = await _context.Clients
                .AnyAsync(c => c.Email == dto.Email && c.ClientId != id);
            if (exists)
            {
                throw new InvalidOperationException("Клиент с таким email уже существует");
            }

            client.LastName = dto.LastName;
            client.FirstName = dto.FirstName;
            client.MidName = dto.MidName;
            client.Phone = dto.Phone;
            client.Email = dto.Email;
            client.BirthDate = dto.BirthDate;
            client.BranchId = dto.BranchId;

            await _context.SaveChangesAsync();

            await _context.Entry(client).Reference(c => c.Branch).LoadAsync();

            return MapToDto(client);
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            var client = await _context.Clients.FindAsync(id);
            if (client == null) return false;

            _context.Clients.Remove(client);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ClientDto>> SearchClientsAsync(string searchTerm)
        {
            var clients = await _context.Clients
                .Include(c => c.Branch)
                .Include(c => c.Subscriptions)
                    .ThenInclude(s => s.SubscriptionType)
                .Where(c =>
                    c.LastName.Contains(searchTerm) ||
                    c.FirstName.Contains(searchTerm) ||
                    c.Phone.Contains(searchTerm) ||
                    c.Email.Contains(searchTerm))
                .ToListAsync();

            return clients.Select(MapToDto).ToList();
        }

        /// <summary>
        /// Преобразование модели в DTO
        /// </summary>
        private static ClientDto MapToDto(Client client)
        {
            var activeSubscription = client.Subscriptions?
                .FirstOrDefault(s => s.Status == SubscriptionStatus.Active);

            string status = "Нет абонемента";
            if (activeSubscription != null)
            {
                status = "Активен";
            }
            else if (client.Subscriptions?.Any(s => s.Status == SubscriptionStatus.Expired) == true)
            {
                status = "Истёк";
            }

            return new ClientDto
            {
                ClientId = client.ClientId,
                FullName = client.FullName,
                Phone = client.Phone,
                Email = client.Email,
                BirthDate = client.BirthDate,
                BranchName = client.Branch?.Name ?? "",
                ActiveSubscription = activeSubscription?.SubscriptionType?.Title,
                SubscriptionEndDate = activeSubscription?.EndDate,
                Status = status
            };
        }
    }
}