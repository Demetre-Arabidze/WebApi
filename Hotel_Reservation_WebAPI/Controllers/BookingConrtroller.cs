using Hotel_Reservation_WebAPI.Models.Booking;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController(IBookingService bookingService) : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var booking = await bookingService.GetByIdAsync(id);

            if (booking is null)
                return NotFound();

            return Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingDto request)
        {
            var id = await bookingService.CreateAsync(request);

            return Ok(id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateBookingDto request)
        {
            await bookingService.UpdateAsync(id, request);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await bookingService.DeleteAsync(id);

            return NoContent();
        }
    }
}
