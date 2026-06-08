using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Exceptions;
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
            if (request is null)
                throw new BadRequestException("Request cannot be null");

            if (string.IsNullOrWhiteSpace(request.CategoryName))
                throw new BadRequestException("Category name is required");

            if (request.CategoryName.Length > 50)
                throw new BadRequestException("Category name cannot exceed 50 characters");

            var exists = await categoryRepository.ExistsAsync(
                c => c.CategoryName == request.CategoryName);

            if (exists)
                throw new ConflictException("Category already exists");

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
            if (id == Guid.Empty)
                throw new BadRequestException("Category id is required");

            var category = await categoryRepository.GetAsync(c => c.Id == id);

            if (category is null)
                throw new NotFoundException($"Category with id {id} not found");

            return mapper.Map<CategoryForGettingDto>(category);
        }

        public async Task<int> UpdateCategoryAsync(CategoryForUpdatingDto request)
        {
            if (request is null)
                throw new BadRequestException("Request cannot be null");

            if (request.Id == Guid.Empty)
                throw new BadRequestException("Category id is required");

            if (string.IsNullOrWhiteSpace(request.CategoryName))
                throw new BadRequestException("Category name is required");

            var category = await categoryRepository.GetAsync(c => c.Id == request.Id);

            if (category is null)
                throw new NotFoundException($"Category with id {request.Id} not found");

            var exists = await categoryRepository.ExistsAsync(
                c => c.CategoryName == request.CategoryName && c.Id != request.Id);

            if (exists)
                throw new ConflictException("Category name already exists");

            category.CategoryName = request.CategoryName;

            categoryRepository.Update(category);
            return await categoryRepository.SaveAsync();
        }

        public async Task<int> DeleteCategoryAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Category id is required");

            var category = await categoryRepository.GetAsync(c => c.Id == id);

            if (category is null)
                throw new NotFoundException($"Category with id {id} not found");

            categoryRepository.Remove(category);

            return await categoryRepository.SaveAsync();
        }
    }
}
