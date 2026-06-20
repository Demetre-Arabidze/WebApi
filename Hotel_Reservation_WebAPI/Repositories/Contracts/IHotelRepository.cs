using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;

namespace Hotel_Reservation_WebAPI.Repositories.Contracts
{
    public interface IHotelRepository : IRepositoryBase<Hotel, AppDbContext> 
    {
        Task<IEnumerable<Hotel>> GetHotelsByCityAsync(string city);
    }
}
