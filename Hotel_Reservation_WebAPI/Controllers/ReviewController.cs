using Hotel_Reservation_WebAPI.Models.Review;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewController(IReviewService reviewService) : ControllerBase
    {
        [HttpGet("hotel/{hotelId:guid}")]
        public async Task<IActionResult> GetByHotel(Guid hotelId)
        {
            var reviews = await reviewService.GetByHotelIdAsync(hotelId);

            return Ok(reviews);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var review = await reviewService.GetByIdAsync(id);

            if (review is null)
                return NotFound();

            return Ok(review);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateReviewDto request)
        {
            var id = await reviewService.CreateAsync(request);

            return Ok(id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateReviewDto request)
        {
            await reviewService.UpdateAsync(id, request);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await reviewService.DeleteAsync(id);

            return NoContent();
        }
    }
}
