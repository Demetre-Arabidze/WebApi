using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Models.Common;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface IProductService
    {
        Task<int> CreateNewProductAsync(ProductForCreatingDto request);
        Task<IEnumerable<ProductForGettingDto>> GetAllProductsAsync();
        Task<ProductForGettingDto> GetProductByIdAsync(Guid productId);
        Task<PagedResponseDto<ProductListForGettingDto>> GetProductsByCategoryId(Guid categoryId, PagedRequestDto parameters);
        Task<int> DeleteProductAsync(Guid productId);
        Task<int> UpdateProductAsync(ProductForUpdatingDto request);
    }
}
