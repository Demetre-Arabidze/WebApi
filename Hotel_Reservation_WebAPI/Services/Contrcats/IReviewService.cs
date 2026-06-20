using Hotel_Reservation_WebAPI.Models.Review;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface IReviewService
    {
        Task<IEnumerable<GetReviewDto>> GetByHotelIdAsync(Guid hotelId);
        Task<GetReviewDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateReviewDto request);
        Task<int> UpdateAsync(Guid id, UpdateReviewDto request);
        Task<int> DeleteAsync(Guid id);
    }
}
