using Hotel_Reservation_WebAPI.Models.Room;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoomController(IRoomService roomService) : ControllerBase
    {
        [HttpGet("hotel/{hotelId:guid}")]
        public async Task<IActionResult> GetByHotel(Guid hotelId)
        {
            var rooms = await roomService.GetByHotelIdAsync(hotelId);
            return Ok(rooms);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var room = await roomService.GetByIdAsync(id);

            if (room is null)
                return NotFound();

            return Ok(room);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateRoomDto request)
        {
            var id = await roomService.CreateAsync(request);

            return Ok(id);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(Guid id, UpdateRoomDto request)
        {
            await roomService.UpdateAsync(id, request);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await roomService.DeleteAsync(id);

            return NoContent();
        }
    }
}
