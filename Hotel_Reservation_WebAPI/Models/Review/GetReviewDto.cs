namespace Hotel_Reservation_WebAPI.Models.Review
{
    public class GetReviewDto
    {
        public Guid Id { get; set; }

        public int Rating { get; set; }

        public string Comment { get; set; }

        public string CustomerName { get; set; }
    }
}
