using Hotel_Reservation_WebAPI.Models.Hotel;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HotelController(IHotelService hotelService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var hotels = await hotelService.GetAllAsync();
            return Ok(hotels);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var hotel = await hotelService.GetByIdAsync(id);

            if (hotel is null)
                return NotFound();

            return Ok(hotel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateHotelDto request)
        {
            var id = await hotelService.CreateAsync(request);

            return Ok(id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateHotelDto request)
        {
            await hotelService.UpdateAsync(id, request);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await hotelService.DeleteAsync(id);

            return NoContent();
        }
    }
}
