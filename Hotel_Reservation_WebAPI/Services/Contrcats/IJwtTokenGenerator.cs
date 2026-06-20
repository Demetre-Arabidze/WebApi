using Hotel_Reservation_WebAPI.Models.Authentication;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> roles);
    }
}
