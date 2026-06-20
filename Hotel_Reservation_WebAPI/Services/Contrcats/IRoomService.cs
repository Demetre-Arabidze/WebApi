using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Room;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IRoomService
    {
        Task<IEnumerable<GetRoomDto>> GetByHotelIdAsync(Guid hotelId);
        Task<GetRoomDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateRoomDto request);
        Task<int> UpdateAsync(Guid id, UpdateRoomDto request);
        Task<int> DeleteAsync(Guid id);
    }
}
