using ECommerce_WebAPI.Models.Product;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IProductService
    {
        Task<int> CreateNewProductAsync(ProductForCreatingDto request);
        Task<IEnumerable<ProductForGettingDto>> GetAllProductsAsync();
        Task<ProductForGettingDto?> GetProductByIdAsync(Guid productId);
        //TODO Product Details...
        Task<int> DeleteProductAsync(Guid productId);
        Task<int> UpdateProductAsync(ProductForUpdatingDto request);
    }
}
