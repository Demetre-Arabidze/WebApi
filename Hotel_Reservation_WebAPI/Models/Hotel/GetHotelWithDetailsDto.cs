using Hotel_Reservation_WebAPI.Models.Room;
using Hotel_Reservation_WebAPI.Models.Review;

namespace Hotel_Reservation_WebAPI.Models.Hotel
{
    public class GetHotelWithDetailsDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string Country { get; set; }

        public string City { get; set; }

        public string Address { get; set; }

        public double Rating { get; set; }

        public List<GetRoomDto> Rooms { get; set; }

        public List<GetReviewDto> Reviews { get; set; }
    }
}
