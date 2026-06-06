using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Repository.Contracts;
using ECommerce_WebAPI.Services.Cotracts;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace ECommerce_WebAPI.Services
{
    public class ProductService(IProductRepository productRepository, IMapper mapper) : IProductService
    {
        public async Task<int> CreateNewProductAsync(ProductForCreatingDto request)
        {
            var newProduct = mapper.Map<Product>(request);
            await productRepository.AddAsync(newProduct);
            return await productRepository.SaveAsync();
        }

        public async Task<int> DeleteProductAsync(Guid productId)
        {
            var product = await productRepository.GetAsync(p => p.Id == productId);
            if (product is null)
                return 0;

            productRepository.Remove(product);
            return await productRepository.SaveAsync();
        }

        public async Task<IEnumerable<ProductForGettingDto>> GetAllProductsAsync()
        {
            //TODO Optimize...
            var products = (await productRepository.GetAllAsync(
                    includes: p => p.Category)
                ).Items;

            var result = mapper.Map<IEnumerable<ProductForGettingDto>>(products);
            return result;
        }

        public async Task<ProductForGettingDto> GetProductByIdAsync(Guid productId)
        {
            var product = await productRepository.GetAsync(
                p => p.Id == productId,
                include: q => q.Include(p => p.Category)
            );

            if (product is null)
                return null;

            return mapper.Map<ProductForGettingDto>(product);
        }

        public async Task<int> UpdateProductAsync(ProductForUpdatingDto request)
        {
            var product = await productRepository.GetAsync(p => p.Id == request.Id);
            if (product is null)
                return 0;

            product.ProductName = request.ProductName;
            product.Price = request.Price;
            product.Quantity = request.Quantity;
            product.CategoryId = request.CategoryId;
            product.SupplierId = request.SupplierId;

            productRepository.Update(product);
            return await productRepository.SaveAsync();
        }
    }
}
