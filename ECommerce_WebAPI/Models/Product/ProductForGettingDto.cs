using ECommerce_WebAPI.Models.Category;

namespace ECommerce_WebAPI.Models.Product
{
    public class ProductForGettingDto
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public CategoryForGettingDto Category { get; set; }
    }
}
