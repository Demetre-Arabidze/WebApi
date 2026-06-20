using Hotel_Reservation_WebAPI.Entities.Enums;

namespace Hotel_Reservation_WebAPI.Models.Room
{
    public class GetRoomDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public RoomType RoomType { get; set; }

        public decimal PricePerNight { get; set; }

        public int MaxGuests { get; set; }

        public bool IsActive { get; set; }
    }
}
