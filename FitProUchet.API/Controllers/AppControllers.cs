using FitProUchet.Application.DTOs;
using FitProUchet.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitProUchet.Domain.Enums;

namespace FitProUchet.API.Controllers
{
    // === ГЛАВНАЯ СТРАНИЦА (СТАТИСТИКА) ===
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly FitProDbContext _context;
        public DashboardController(FitProDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<DashboardStatsDto>> GetStats()
        {
            var today = DateTime.Today;
            var threeDaysLater = today.AddDays(3);

            var stats = new DashboardStatsDto
            {
                // Активные абонементы
                ActiveSubscriptions = await _context.Subscriptions
                    .CountAsync(s => s.Status == SubscriptionStatus.Active),

                // Занятия сегодня
                VisitsToday = await _context.Schedules
                    .Where(s => s.StartTime.Date == today)
                    .CountAsync(),

                // Выручка за сегодня
                RevenueToday = await _context.Payments
                    .Where(p => p.PayDate.Date == today)
                    .SumAsync(p => (decimal?)p.Amount) ?? 0, // (decimal?) нужно, если сумма null

                // Истекают скоро
                ExpiringSoon = await _context.Subscriptions
                    .CountAsync(s => s.Status == SubscriptionStatus.Active &&
                                     s.EndDate <= threeDaysLater &&
                                     s.EndDate >= today)
            };

            return Ok(stats);
        }
    }

    // === ОТЧЁТЫ ===
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly FitProDbContext _context;
        public ReportsController(FitProDbContext context) => _context = context;

        // Отчет по выручке за последние 6 месяцев
        [HttpGet("revenue")]
        public async Task<ActionResult<List<RevenueReportDto>>> GetRevenue()
        {
            var data = await _context.Payments
                .GroupBy(p => new { p.PayDate.Year, p.PayDate.Month })
                .Select(g => new RevenueReportDto
                {
                    Period = $"{g.Key.Month:00}.{g.Key.Year}",
                    PaymentsCount = g.Count(),
                    TotalAmount = g.Sum(p => p.Amount)
                })
                .OrderByDescending(r => r.Period)
                .Take(6)
                .ToListAsync();

            return Ok(data);
        }
    }

    // === ОСТАЛЬНЫЕ КОНТРОЛЛЕРЫ (Как были, но собраны здесь) ===
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly FitProDbContext _c; public EmployeesController(FitProDbContext c) => _c = c;
        [HttpGet] public async Task<ActionResult<List<EmployeeDto>>> GetAll() => Ok(await _c.Employees.Include(e => e.Role).Select(e => new EmployeeDto { EmployeeId = e.EmployeeId, FullName = e.LastName + " " + e.FirstName, Phone = e.Phone, Email = e.Email, Role = e.Role.Title }).ToListAsync());
    }

    [ApiController]
    [Route("api/[controller]")]
    public class SchedulesController : ControllerBase
    {
        private readonly FitProDbContext _c; public SchedulesController(FitProDbContext c) => _c = c;
        [HttpGet] public async Task<ActionResult<List<ScheduleDto>>> GetAll() => Ok(await _c.Schedules.Include(s => s.Trainer).Include(s => s.Room).OrderBy(s => s.StartTime).Select(s => new ScheduleDto { ScheduleId = s.ScheduleId, Title = s.Title, StartTime = s.StartTime, EndTime = s.EndTime, TrainerName = s.Trainer.LastName + " " + s.Trainer.FirstName, RoomName = s.Room.Title, Capacity = s.Capacity }).ToListAsync());
    }

    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly FitProDbContext _c; public PaymentsController(FitProDbContext c) => _c = c;
        [HttpGet] public async Task<ActionResult<List<PaymentDto>>> GetAll() => Ok(await _c.Payments.Include(p => p.Subscription).ThenInclude(s => s.Client).Include(p => p.Subscription).ThenInclude(s => s.SubscriptionType).OrderByDescending(p => p.PayDate).Select(p => new PaymentDto { PaymentId = p.PaymentId, Amount = p.Amount, PayDate = p.PayDate, PaymentMethod = p.PaymentMethod, ClientName = p.Subscription.Client.LastName + " " + p.Subscription.Client.FirstName, SubscriptionType = p.Subscription.SubscriptionType.Title }).ToListAsync());
    }
}