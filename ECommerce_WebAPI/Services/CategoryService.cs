using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Models.Category;
using ECommerce_WebAPI.Repository.Contracts;
using ECommerce_WebAPI.Services.Cotracts;
using MapsterMapper;

namespace ECommerce_WebAPI.Services
{
    public class CategoryService(ICategoryRepository categoryRepository, IMapper mapper) : ICategoryService
    {
        public async Task<int> CreateCategoryAsync(CategoryForCreatingDto request)
        {
            var category = mapper.Map<Category>(request);

            await categoryRepository.AddAsync(category);
            return await categoryRepository.SaveAsync();
        }

        public async Task<IEnumerable<CategoryForGettingDto>> GetAllCategoriesAsync()
        {
            var categories = (await categoryRepository.GetAllAsync()).Items;

            return mapper.Map<IEnumerable<CategoryForGettingDto>>(categories);
        }

        public async Task<CategoryForGettingDto?> GetCategoryByIdAsync(Guid id)
        {
            var category = await categoryRepository.GetAsync(c => c.Id == id);

            if (category is null)
                return null;

            return mapper.Map<CategoryForGettingDto>(category);
        }

        public async Task<int> UpdateCategoryAsync(CategoryForUpdatingDto request)
        {
            var category = await categoryRepository.GetAsync(c => c.Id == request.Id);

            if (category is null)
                return 0;

            category.CategoryName = request.CategoryName;

            categoryRepository.Update(category);
            return await categoryRepository.SaveAsync();
        }

        public async Task<int> DeleteCategoryAsync(Guid id)
        {
            var category = await categoryRepository.GetAsync(c => c.Id == id);

            if (category is null)
                return 0;

            categoryRepository.Remove(category);
            return await categoryRepository.SaveAsync();
        }
    }
}
