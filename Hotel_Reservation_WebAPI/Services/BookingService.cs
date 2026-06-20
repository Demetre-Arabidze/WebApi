using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Booking;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Services
{
    public class BookingService(
            IBookingRepository bookingRepository,
            IMapper mapper) : IBookingService
    {
        public async Task<GetBookingDto?> GetByIdAsync(Guid id)
        {
            var booking = await bookingRepository.GetAsync(
                b => b.Id == id,
                tracking: false,
                include: q => q
                    .Include(b => b.Customer)
                    .Include(b => b.Room)
                        .ThenInclude(r => r.Hotel));

            if (booking is null)
                return null;

            return mapper.Map<GetBookingDto>(booking);
        }

        public async Task<Guid> CreateAsync(CreateBookingDto request)
        {
            var booking = mapper.Map<Booking>(request);

            await bookingRepository.AddAsync(booking);
            await bookingRepository.SaveAsync();

            return booking.Id;
        }

        public async Task<int> UpdateAsync(Guid id, UpdateBookingDto request)
        {
            var booking = await bookingRepository.GetAsync(b => b.Id == id);

            if (booking is null)
                throw new Exception($"Booking with id {id} not found.");

            mapper.Map(request, booking);

            bookingRepository.Update(booking);

            return await bookingRepository.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var booking = await bookingRepository.GetAsync(b => b.Id == id);

            if (booking is null)
                throw new Exception($"Booking with id {id} not found.");

            bookingRepository.Remove(booking);

            return await bookingRepository.SaveAsync();
        }
    }
}
