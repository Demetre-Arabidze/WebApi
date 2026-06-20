using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Customer;

namespace Hotel_Reservation_WebAPI.Services.Contrcats
{
    public interface ICustomerService
    {
        Task<IEnumerable<GetCustomerDto>> GetAllAsync();
        Task<GetCustomerDto> GetByIdAsync(Guid id);
        Task<Guid> CreateAsync(CreateCustomerDto request);
    }
}
