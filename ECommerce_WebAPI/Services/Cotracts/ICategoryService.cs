using ECommerce_WebAPI.Models.Category;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface ICategoryService
    {
        Task<int> CreateCategoryAsync(CategoryForCreatingDto request);
        Task<IEnumerable<CategoryForGettingDto>> GetAllCategoriesAsync();
        Task<CategoryForGettingDto?> GetCategoryByIdAsync(Guid id);
        Task<int> UpdateCategoryAsync(CategoryForUpdatingDto request);
        Task<int> DeleteCategoryAsync(Guid id);
    }
}
