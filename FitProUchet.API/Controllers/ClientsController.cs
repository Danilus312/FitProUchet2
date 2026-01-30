using FitProUchet.Application.DTOs.Client;
using FitProUchet.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FitProUchet.API.Controllers
{
    /// <summary>
    /// Контроллер для работы с клиентами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly IClientService _clientService;

        public ClientsController(IClientService clientService)
        {
            _clientService = clientService;
        }

        /// <summary>
        /// Получить всех клиентов
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<ClientDto>>> GetAll()
        {
            var clients = await _clientService.GetAllClientsAsync();
            return Ok(clients);
        }

        /// <summary>
        /// Получить клиента по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<ClientDto>> GetById(int id)
        {
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null)
            {
                return NotFound(new { message = "Клиент не найден" });
            }
            return Ok(client);
        }

        /// <summary>
        /// Создать нового клиента
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<ClientDto>> Create([FromBody] CreateClientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var client = await _clientService.CreateClientAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = client.ClientId }, client);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Обновить клиента
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<ClientDto>> Update(int id, [FromBody] CreateClientDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var client = await _clientService.UpdateClientAsync(id, dto);
                if (client == null)
                {
                    return NotFound(new { message = "Клиент не найден" });
                }
                return Ok(client);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Удалить клиента
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _clientService.DeleteClientAsync(id);
            if (!result)
            {
                return NotFound(new { message = "Клиент не найден" });
            }
            return NoContent();
        }

        /// <summary>
        /// Поиск клиентов
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<List<ClientDto>>> Search([FromQuery] string term)
        {
            if (string.IsNullOrWhiteSpace(term))
            {
                return BadRequest(new { message = "Введите поисковый запрос" });
            }

            var clients = await _clientService.SearchClientsAsync(term);
            return Ok(clients);
        }
    }
}