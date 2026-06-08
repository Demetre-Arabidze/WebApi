using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Exceptions;
using ECommerce_WebAPI.Models.Common;
using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Repository;
using ECommerce_WebAPI.Repository.Contracts;
using ECommerce_WebAPI.Services.Cotracts;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ECommerce_WebAPI.Services
{
    public class ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ISupplierRepository supplierRepository,
        IMapper mapper) : IProductService
    {
        public async Task<int> CreateNewProductAsync(ProductForCreatingDto request)
        {
            if (request is null)
                throw new BadRequestException($"Request model is required");

            if (request.ProductName.Length > 100)
                throw new BadRequestException("Product name length can't exceed 100");

            if (request.Price < 0)
                throw new BadRequestException("Product price can't be a negative number");

            if (request.Quantity < 0)
                throw new BadRequestException("Product quantity can't be a negative number");

            if (request.CategoryId == Guid.Empty)
                throw new BadRequestException("Product category id is required");

            if (request.SupplierId == Guid.Empty)
                throw new BadRequestException("Product supplier id is required");

            if (!await CategoryExists(request.CategoryId))
                throw new BadRequestException("Category not found");

            if (!await SupplierExists(request.SupplierId))
                throw new BadRequestException("Supplier not found");

            if (await productRepository.ExistsAsync(p => p.ProductName == request.ProductName))
                throw new ConflictException("Product already exists");

            var newProduct = mapper.Map<Product>(request);
            await productRepository.AddAsync(newProduct);
            return await productRepository.SaveAsync();
        }

        public async Task<int> DeleteProductAsync(Guid productId)
        {
            if (productId == Guid.Empty)
                throw new BadRequestException("Product id is required");

            var product = await productRepository.GetAsync(p => p.Id == productId);

            if (product is null)
                throw new NotFoundException($"Product with ID {productId} not found.");

            productRepository.Remove(product);
            return await productRepository.SaveAsync();
        }

        public async Task<IEnumerable<ProductForGettingDto>> GetAllProductsAsync()
        {
            var products = await productRepository.GetAllAsync();

            if (products.Items.Count() == 0)
                return Enumerable.Empty<ProductForGettingDto>();

            var result = mapper.Map<IEnumerable<ProductForGettingDto>>(products.Items);
            return result;
        }

        public async Task<ProductForGettingDto> GetProductByIdAsync(Guid productId)
        {
            if (productId == Guid.Empty)
                throw new BadRequestException("Product id is required");

            var product = await productRepository.GetAsync(
                    filter: p => p.Id == productId,
                    include: p => p
                            .Include(p => p.Category)
                            .Include(p => p.Supplier)
            );

            if (product is null)
                throw new NotFoundException($"Product with id: {productId} not found");

            return mapper.Map<ProductForGettingDto>(product);
        }

        public async Task<PagedResponseDto<ProductListForGettingDto>> GetProductsByCategoryId(Guid categoryId, PagedRequestDto parameters)
        {
            if (categoryId == Guid.Empty)
                throw new BadRequestException("Category id is required");

            var categoryExsists = await categoryRepository.ExistsAsync(c => c.Id == categoryId);

            if (!categoryExsists)
                throw new NotFoundException("Category not found");

            Expression<Func<Product, object>> orderBy = parameters.SortBy?.ToLower() switch
            {
                "productname" => p => p.ProductName,
                "price" => p => p.Price,
                _ => p => p.Id
            };

            var products = await productRepository.GetAllAsync(
                orderBy: orderBy,
                ascending: parameters.Ascending,
                pageNumber: parameters.PageNumber,
                pageSize: parameters.PageSize
            );

            if (products.Items.Count() == 0)
                return new PagedResponseDto<ProductListForGettingDto>
                {
                    Items = Enumerable.Empty<ProductListForGettingDto>(),
                    TotalCount = 0,
                    PageNumber = parameters.PageNumber,
                    PageSize = parameters.PageSize
                };

            var result = mapper.Map<IEnumerable<ProductListForGettingDto>>(products.Items);
            return new PagedResponseDto<ProductListForGettingDto>
            {
                Items = result,
                TotalCount = products.TotalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        public async Task<int> UpdateProductAsync(ProductForUpdatingDto request)
        {
            if (request is null)
                throw new BadRequestException($"Request model is required");

            if (request.Id == Guid.Empty)
                throw new BadRequestException("Product id is required");

            if (request.ProductName.Length > 100)
                throw new BadRequestException("Product name length can't exceed 100");

            if (request.Price < 0)
                throw new BadRequestException("Product price can't be a negative number");

            if (request.Quantity < 0)
                throw new BadRequestException("Product quantity can't be a negative number");

            if (request.CategoryId == Guid.Empty)
                throw new BadRequestException("Product category id is required");

            if (request.SupplierId == Guid.Empty)
                throw new BadRequestException("Product supplier id is required");

            if (!await CategoryExists(request.CategoryId))
                throw new BadRequestException("Category not found");

            if (!await SupplierExists(request.SupplierId))
                throw new BadRequestException("Supplier not found");

            var product = await productRepository.GetAsync(p => p.Id == request.Id);

            if (product is null)
                throw new NotFoundException($"Product with id: {request.Id} not found");

            mapper.Map(request, product);
            productRepository.Update(product);
            return await productRepository.SaveAsync();
        }



        private async Task<bool> CategoryExists(Guid categoryId)
            => await categoryRepository.ExistsAsync(c => c.Id == categoryId);

        private async Task<bool> SupplierExists(Guid supplierId)
            => await supplierRepository.ExistsAsync(s => s.Id == supplierId);

    }
}
