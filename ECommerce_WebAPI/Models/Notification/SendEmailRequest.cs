namespace ECommerce_WebAPI.Models.Notification
{
    public record SendEmailRequest(string to, string subject, string body);
}
