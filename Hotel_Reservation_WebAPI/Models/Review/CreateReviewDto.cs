namespace Hotel_Reservation_WebAPI.Models.Review
{
    public class CreateReviewDto
    {
        public Guid CustomerId { get; set; }

        public Guid HotelId { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }
    }
}
