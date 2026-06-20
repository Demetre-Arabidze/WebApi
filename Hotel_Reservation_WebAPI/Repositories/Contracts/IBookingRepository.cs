using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;

namespace Hotel_Reservation_WebAPI.Repositories.Contracts
{
    public interface IBookingRepository : IRepositoryBase<Booking, AppDbContext>
    {
        Task<bool> IsRoomAvailable(Guid roomId, DateTime checkIn, DateTime checkOut);
    }
}
