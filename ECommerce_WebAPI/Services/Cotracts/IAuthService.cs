using ECommerce_WebAPI.Models.Authentication;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IAuthService
    {
        Task<string> RegisterAdminAsync(RegistrationRequestDto registrationRequestDto);
        Task<string> RegisterSupplierAsync(RegistrationRequestDto registrationRequestDto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
    }
}
