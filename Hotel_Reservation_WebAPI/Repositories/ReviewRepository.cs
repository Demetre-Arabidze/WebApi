using Hotel_Reservation_WebAPI.Data;
using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Repositories.Base;
using Hotel_Reservation_WebAPI.Repositories.Contracts;

namespace Hotel_Reservation_WebAPI.Repositories
{
    public class ReviewRepository : RepositoryBase<Review, AppDbContext>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }
    }
}
