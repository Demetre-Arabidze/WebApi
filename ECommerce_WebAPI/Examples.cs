using ECommerce_WebAPI.Models.Authentication;
using ECommerce_WebAPI.Models.Category;
using ECommerce_WebAPI.Models.Notification;
using ECommerce_WebAPI.Models.Product;
using Swashbuckle.AspNetCore.Filters;

namespace ECommerce_WebAPI
{
    public sealed record ProductForCreatingDtoExample : IExamplesProvider<ProductForCreatingDto>
    {
        public ProductForCreatingDto GetExamples()
        {
            return new ProductForCreatingDto()
            {
                ProductName = "Apple iPhone 14 Pro Max",
                Price = 1099.99m,
                Quantity = 10,
                CategoryId = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                SupplierId = Guid.Parse("22222222-0000-0000-0000-000000000001")
            };
        }

    }


    public sealed record ProductForUpdatingDtoExample : IExamplesProvider<ProductForUpdatingDto>
    {
        public ProductForUpdatingDto GetExamples()
        {
            return new ProductForUpdatingDto()
            {
                ProductName = "Updated Apple iPhone 14 Pro Max",
                Price = 1099.99m,
                Quantity = 10,
                CategoryId = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                SupplierId = Guid.Parse("22222222-0000-0000-0000-000000000001")
            };
        }
    }

    public sealed record CategoryForUpdatingDtoExample : IExamplesProvider<CategoryForUpdatingDto>
    {
        public CategoryForUpdatingDto GetExamples() =>
            new CategoryForUpdatingDto() { Id = Guid.Parse("11111111-0000-0000-0000-000000000001"), CategoryName = "Updated Test Category" };
    }

    public sealed record RegistrationRequestDtoExample : IExamplesProvider<RegistrationRequestDto>
    {
        public RegistrationRequestDto GetExamples() =>
            new RegistrationRequestDto() { Email = "arabidzedemetre321@gmail.com", Password = "Admin123456789!" };
    }

    public sealed record LoginRequestDtoExample : IExamplesProvider<LoginRequestDto>
    {
        public LoginRequestDto GetExamples() =>
            new LoginRequestDto() { UserName = "arabidzedemetre321@gmail.com", Password = "Admin123456789!" };
    }

    public sealed record SendEmailRequestDtoExample : IExamplesProvider<SendEmailRequest>
    {
        public SendEmailRequest GetExamples()
            => new SendEmailRequest(to: "arabidzedemetre321@gmail.com", subject: "Test Subject", body: "<h3>Test Body</h3>");
    }
}
