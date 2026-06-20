using Hotel_Reservation_WebAPI.Entities.Enums;

namespace Hotel_Reservation_WebAPI.Models.Booking
{
    public class GetBookingDto
    {
        public Guid Id { get; set; }

        public DateTime CheckInDate { get; set; }

        public DateTime CheckOutDate { get; set; }

        public decimal TotalPrice { get; set; }

        public BookingStatus Status { get; set; }

        public string CustomerName { get; set; }

        public string HotelName { get; set; }

        public string RoomName { get; set; }
    }
}
