using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Hotel;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Services
{
    public class HotelService(
       IHotelRepository hotelRepository,
       IMapper mapper) : IHotelService
    {
        public async Task<IEnumerable<GetHotelDto>> GetAllAsync()
        {
            var hotels = await hotelRepository.GetAllAsync(
                tracking: false);

            return mapper.Map<IEnumerable<GetHotelDto>>(hotels.Items);
        }

        public async Task<GetHotelWithDetailsDto> GetByIdAsync(Guid id)
        {
            var hotel = await hotelRepository.GetAsync(
                h => h.Id == id,
                tracking: false,
                include: q => q
                    .Include(h => h.Rooms)
                    .Include(h => h.Reviews));

            if (hotel is null)
                return null;

            return mapper.Map<GetHotelWithDetailsDto>(hotel);
        }

        public async Task<Guid> CreateAsync(CreateHotelDto request)
        {
            var hotel = mapper.Map<Hotel>(request);

            await hotelRepository.AddAsync(hotel);
            await hotelRepository.SaveAsync();

            return hotel.Id;
        }

        public async Task<int> UpdateAsync(Guid id, UpdateHotelDto request)
        {
            var hotel = await hotelRepository.GetAsync(h => h.Id == id);

            if (hotel is null)
                throw new Exception($"Hotel with id {id} not found.");

            mapper.Map(request, hotel);

            hotelRepository.Update(hotel);

            return await hotelRepository.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var hotel = await hotelRepository.GetAsync(h => h.Id == id);

            if (hotel is null)
                throw new Exception($"Hotel with id {id} not found.");

            hotelRepository.Remove(hotel);

            return await hotelRepository.SaveAsync();
        }
    }
}
