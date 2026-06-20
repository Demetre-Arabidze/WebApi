namespace Hotel_Reservation_WebAPI.Models.Customer
{
    public class GetCustomerDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string PhoneNumber { get; set; }
    }
}
