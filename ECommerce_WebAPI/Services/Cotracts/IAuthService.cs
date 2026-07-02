using ECommerce_WebAPI.Models.Authentication;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IAuthService
    {
        Task<string> RegisterAdminAsync(RegistrationRequestDto registrationRequestDto, string accountConfirmationUrl = null);
        Task<string> RegisterSupplierAsync(RegistrationRequestDto registrationRequestDto, string accountConfirmationUrl = null);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
        Task ConfirmEmailAsync(string userId, string token);
    }
}
