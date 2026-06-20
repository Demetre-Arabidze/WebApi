using Hotel_Reservation_WebAPI.Models.Authentication;
using Hotel_Reservation_WebAPI.Services.Contrcats;

namespace Hotel_Reservation_WebAPI.Services
{
    public class JwtTokenGenerator : IJwtTokenGenerator
    {
        public string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> roles)
        {
            throw new NotImplementedException();
        }
    }
}
