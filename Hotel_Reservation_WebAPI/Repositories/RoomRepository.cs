using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Repositories
{
    public class RoomRepository : RepositoryBase<Room, AppDbContext>, IRoomRepository
    {
        private readonly AppDbContext _context;

        public RoomRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Room>> GetAvailableRooms(Guid hotelId)
        {
            return await _context.Rooms
                .Include(r => r.Bookings)
                .Where(r => r.HotelId == hotelId && r.IsActive)
                .ToListAsync();
        }
    }
}
