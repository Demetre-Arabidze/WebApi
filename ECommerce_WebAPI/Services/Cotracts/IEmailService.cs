using ECommerce_WebAPI.Models.Notification;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IEmailService
    {
        Task<SendEmailResponse> Send(string to, string subject, string body);
    }
}
