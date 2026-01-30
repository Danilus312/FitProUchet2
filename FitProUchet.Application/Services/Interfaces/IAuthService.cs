using FitProUchet.Application.DTOs.Auth;

namespace FitProUchet.Application.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResultDto> LoginAsync(LoginDto loginDto);
    }
}