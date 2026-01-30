using FitProUchet.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace FitProUchet.Infrastructure.Data
{
    // Этот класс нужен ТОЛЬКО для команд Update-Database и Add-Migration
    public class FitProDbContextFactory : IDesignTimeDbContextFactory<FitProDbContext>
    {
        public FitProDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FitProDbContext>();

            // ВАЖНО: Тут прописан ваш сервер .\SQLEXPRESS01
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS01;Database=FitProDB;Trusted_Connection=True;TrustServerCertificate=True;");

            return new FitProDbContext(optionsBuilder.Options);
        }
    }
}