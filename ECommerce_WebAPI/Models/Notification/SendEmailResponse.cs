namespace ECommerce_WebAPI.Models.Notification
{
    public record SendEmailResponse(bool success, string message, Exception error = null);
}
