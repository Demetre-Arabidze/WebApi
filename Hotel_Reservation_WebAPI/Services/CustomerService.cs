using Hotel_Reservation_WebAPI.Entities;
using Hotel_Reservation_WebAPI.Models.Customer;
using Hotel_Reservation_WebAPI.Repositories.Contracts;
using Hotel_Reservation_WebAPI.Services.Contrcats;
using MapsterMapper;

namespace Hotel_Reservation_WebAPI.Services
{
    public class CustomerService(
            ICustomerRepository customerRepository,
            IMapper mapper) : ICustomerService
    {
        public async Task<IEnumerable<GetCustomerDto>> GetAllAsync()
        {
            var customers = await customerRepository.GetAllAsync(
                tracking: false);

            return mapper.Map<IEnumerable<GetCustomerDto>>(customers.Items);
        }

        public async Task<GetCustomerDto> GetByIdAsync(Guid id)
        {
            var customer = await customerRepository.GetAsync(
                c => c.Id == id,
                tracking: false);

            if (customer is null)
                return null;

            return mapper.Map<GetCustomerDto>(customer);
        }

        public async Task<Guid> CreateAsync(CreateCustomerDto request)
        {
            var customer = mapper.Map<Customer>(request);

            await customerRepository.AddAsync(customer);
            await customerRepository.SaveAsync();

            return customer.Id;
        }
    }
}
