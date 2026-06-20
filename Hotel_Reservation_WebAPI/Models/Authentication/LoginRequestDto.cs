namespace Hotel_Reservation_WebAPI.Models.Authentication
{
    public class LoginRequestDto
    {
        public string UserName { get; set; } // Email
        public string Password { get; set; }
    }
}
