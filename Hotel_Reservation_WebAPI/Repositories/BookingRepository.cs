using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Entities.Enums;
using Hotel_Reservation_WebAPI.Repositories.Base;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Repositories
{
    public class BookingRepository : RepositoryBase<Booking, AppDbContext>, IBookingRepository
    {
        private readonly AppDbContext _context;

        public BookingRepository(AppDbContext context) : base(context)
        {
            _context = context; 
        }

        public async Task<bool> IsRoomAvailable(Guid roomId, DateTime checkIn, DateTime checkOut)
        {
            return !await _context.Bookings.AnyAsync(b =>
               b.RoomId == roomId &&
               b.Status == BookingStatus.Booked &&
               b.CheckInDate < checkOut &&
               b.CheckOutDate > checkIn
           );
        }
    }
}
