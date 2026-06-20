using Hotel_Reservation_WebAPI.Models.Authentication;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IAuthService
    {
        Task<string> RegisterAdminAsync(RegistrationRequestDto registrationRequestDto);
        Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequestDto);
    }
}
