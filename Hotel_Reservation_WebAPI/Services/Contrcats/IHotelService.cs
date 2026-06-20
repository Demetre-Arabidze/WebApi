using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Hotel;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IHotelService
    {
        Task<IEnumerable<GetHotelDto>> GetAllAsync();
        Task<GetHotelWithDetailsDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateHotelDto request);
        Task<int> UpdateAsync(Guid id, UpdateHotelDto request);
        Task<int> DeleteAsync(Guid id);
    }
}
