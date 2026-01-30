using System.Text;
using FitProUchet.Application.Services.Implementations;
using FitProUchet.Application.Services.Interfaces;
using FitProUchet.Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// === ИЗМЕНЕНИЕ: Жестко прописываем строку подключения ===
// Так мы исключим ошибку чтения из JSON файла.
// Используем тот же адрес, который сработал в консоли: .\SQLEXPRESS01
var connectionString = "Server=.\\SQLEXPRESS01;Database=FitProDB;Trusted_Connection=True;TrustServerCertificate=True;";

builder.Services.AddDbContext<FitProDbContext>(options =>
    options.UseSqlServer(connectionString));

// Регистрация сервисов
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IClientService, ClientService>();

// JWT
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Если в конфиге пусто, используем дефолтные значения, чтобы не упасть
        var key = builder.Configuration["Jwt:Key"] ?? "MoySekretniyKluchDlyaTokenaMinimum32Simvola!";

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "FitProUchet",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "FitProUchetUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

var app = builder.Build();

// === МЫ УБРАЛИ БЛОК АВТОМАТИЧЕСКОЙ МИГРАЦИИ, ЧТОБЫ ИЗБЕЖАТЬ ОШИБОК ПРИ СТАРТЕ ===

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection(); // Отключено
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();