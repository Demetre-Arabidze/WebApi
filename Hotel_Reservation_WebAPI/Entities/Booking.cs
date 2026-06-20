using Hotel_Reservation_WebAPI.Entities.Enums;

namespace Hotel_Reservation_WebAPI.Entities
{
    public class Booking
    {
        public Guid Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; } 
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; }


        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }

        public Guid RoomId { get; set; }
        public Room Room { get; set; }
    }
}
