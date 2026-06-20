using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Hotel_Reservation_WebAPI.Repositories
{
    public class HotelRepository : RepositoryBase<Hotel, AppDbContext>, IHotelRepository
    {
        private readonly AppDbContext _context;

        public HotelRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Hotel>> GetHotelsByCityAsync(string city)
        {
            return await _context.Hotels
                .Include(h => h.Rooms)
                .Where(h => h.City == city)
                .ToListAsync();
        }
    }
}
