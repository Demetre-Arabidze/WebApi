using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Review;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using MapsterMapper;

namespace Hotel_Reservation_WebAPI.Services
{
    public class ReviewService(
           IReviewRepository reviewRepository,
           IMapper mapper) : IReviewService
    {
        public async Task<IEnumerable<GetReviewDto>> GetByHotelIdAsync(Guid hotelId)
        {
            var reviews = await reviewRepository.GetAllAsync(
                r => r.HotelId == hotelId,
                tracking: false);

            return mapper.Map<IEnumerable<GetReviewDto>>(reviews.Items);
        }

        public async Task<GetReviewDto> GetByIdAsync(Guid id)
        {
            var review = await reviewRepository.GetAsync(
                r => r.Id == id,
                tracking: false);

            if (review is null)
                return null;

            return mapper.Map<GetReviewDto>(review);
        }

        public async Task<Guid> CreateAsync(CreateReviewDto request)
        {
            var review = mapper.Map<Review>(request);

            await reviewRepository.AddAsync(review);
            await reviewRepository.SaveAsync();

            return review.Id;
        }

        public async Task<int> UpdateAsync(Guid id, UpdateReviewDto request)
        {
            var review = await reviewRepository.GetAsync(r => r.Id == id);

            if (review is null)
                throw new Exception($"Review with id {id} not found.");

            mapper.Map(request, review);

            reviewRepository.Update(review);

            return await reviewRepository.SaveAsync();
        }

        public async Task<int> DeleteAsync(Guid id)
        {
            var review = await reviewRepository.GetAsync(r => r.Id == id);

            if (review is null)
                throw new Exception($"Review with id {id} not found.");

            reviewRepository.Remove(review);

            return await reviewRepository.SaveAsync();
        }
    }
}
