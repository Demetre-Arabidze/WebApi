using Hotel_Reservation_WebAPI.Models.Booking;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IBookingService
    {
        Task<GetBookingDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateBookingDto request);
        Task<int> UpdateAsync(Guid id, UpdateBookingDto request);
        Task<int> DeleteAsync(Guid id);
    }
}
