using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Room;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using MapsterMapper;

namespace Hotel_Reservation_WebAPI.Services
{
    public class RoomService(
        IRoomRepository roomRepository,
        IMapper mapper) : IRoomService
    {
        public async Task<IEnumerable<GetRoomDto>> GetByHotelIdAsync(Guid hotelId)
        {
            var rooms = await roomRepository.GetAllAsync(
                r => r.HotelId == hotelId,
                tracking: false);

            return mapper.Map<IEnumerable<GetRoomDto>>(rooms.Items);
        }

        public async Task<GetRoomDto> GetByIdAsync(Guid id)
        {
            var room = await roomRepository.GetAsync(
                r => r.Id == id,
                tracking: false);

            if (room is null)
                return null;

            return mapper.Map<GetRoomDto>(room);
        }

        public async Task<Guid> CreateAsync(CreateRoomDto request)
        {
            var room = mapper.Map<Room>(request);

            await roomRepository.AddAsync(room);
            await roomRepository.SaveAsync();

            return room.Id;
        }

        public async Task<int> UpdateAsync(Guid id, UpdateRoomDto request)
        {
            var room = await roomRepository.GetAsync(r => r.Id == id);

            if (room is null)
                throw new Exception($"Room with id {id} not found.");

            mapper.Map(request, room);

            roomRepository.Update(room);

            return await roomRepository.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var room = await roomRepository.GetAsync(r => r.Id == id);

            if (room is null)
                throw new Exception($"Room with id {id} not found.");

            roomRepository.Remove(room);

            return await roomRepository.SaveAsync();
        }
    }
}
