using Hotel_Reservation_WebAPI.Entities.Enums;

namespace Hotel_Reservation_WebAPI.Entities
{
    public class Room
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public RoomType RoomType { get; set; }
        public decimal PricePerNight { get; set; }
        public int MaxGuests { get; set; }
        public bool IsActive { get; set; }


        public Guid HotelId { get; set; }
        public Hotel Hotel { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}
