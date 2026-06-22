using ECommerce_WebAPI.Models.Authentication;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IJwtTokenGenerator
    {
        string GenerateToken(ApplicationUser applicationUser, IEnumerable<string> roles);
    }
}
