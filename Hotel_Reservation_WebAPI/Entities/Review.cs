namespace Hotel_Reservation_WebAPI.Entities
{
    public class Review
    {
        public Guid Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }


        public Guid CustomerId { get; set; }
        public Customer Customer { get; set; }

        public Guid HotelId { get; set; }
        public Hotel Hotel { get; set; }
    }
}
