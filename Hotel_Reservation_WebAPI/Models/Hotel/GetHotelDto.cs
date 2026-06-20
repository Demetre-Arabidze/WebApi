namespace Hotel_Reservation_WebAPI.Models.Hotel
{
    public class GetHotelDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Country { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

        public double Rating { get; set; }
    }
}
