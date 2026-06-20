namespace Hotel_Reservation_WebAPI.Entities
{
    public class Hotel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public double Rating { get; set; }


        public ICollection<Room> Rooms { get; set; }
        public ICollection<Review> Reviews { get; set; }
    }
}
