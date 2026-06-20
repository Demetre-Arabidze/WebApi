using Hotel_Reservation_WebAPI.Models.Customer;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using Microsoft.AspNetCore.Mvc;

namespace Hotel_Reservation_WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController(ICustomerService customerService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var customers = await customerService.GetAllAsync();
            return Ok(customers);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var customer = await customerService.GetByIdAsync(id);

            if (customer is null)
                return NotFound();

            return Ok(customer);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateCustomerDto request)
        {
            var id = await customerService.CreateAsync(request);

            return Ok(id);
        }
    }
}
