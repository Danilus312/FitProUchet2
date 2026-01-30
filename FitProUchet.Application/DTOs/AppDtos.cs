using System;

namespace FitProUchet.Application.DTOs
{
    // === ДЛЯ ГЛАВНОЙ СТРАНИЦЫ ===
    public class DashboardStatsDto
    {
        public int ActiveSubscriptions { get; set; }
        public int VisitsToday { get; set; }
        public decimal RevenueToday { get; set; }
        public int ExpiringSoon { get; set; } // Абонементы, истекающие через 3 дня
    }

    // === ДЛЯ ОТЧЁТОВ ===
    public class RevenueReportDto
    {
        public string Period { get; set; } = ""; // Например "Январь 2024"
        public int PaymentsCount { get; set; }
        public decimal TotalAmount { get; set; }
    }
    public class BranchDto
    {
        public int BranchId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
    // === СУЩЕСТВУЮЩИЕ DTO ===
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
    }

    public class ScheduleDto
    {
        public int ScheduleId { get; set; }
        public string Title { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string TrainerName { get; set; } = "";
        public string RoomName { get; set; } = "";
        public int Capacity { get; set; }
        public string TimeRange => $"{StartTime:HH:mm} - {EndTime:HH:mm}";
    }

    public class PaymentDto
    {
        public long PaymentId { get; set; }
        public string ClientName { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PayDate { get; set; }
        public string PaymentMethod { get; set; } = "";
        public string SubscriptionType { get; set; } = "";
    }
}