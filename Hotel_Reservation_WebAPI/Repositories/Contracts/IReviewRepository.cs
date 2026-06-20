using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;

namespace Hotel_Reservation_WebAPI.Repositories.Contracts
{
    public interface IReviewRepository : IRepositoryBase<Review, AppDbContext>
    {
    }
}
