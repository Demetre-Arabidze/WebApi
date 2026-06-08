using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Models.Category;
using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Models.Supplier;
using Mapster;

namespace ECommerce_WebAPI.Mapping
{
    public class MappingConfig : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Category, CategoryForGettingDto>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.CategoryName, src => src.CategoryName);

            config.NewConfig<CategoryForCreatingDto, Category>()
                .Map(dest => dest.CategoryName, src => src.CategoryName);

            config.NewConfig<CategoryForUpdatingDto, Category>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.CategoryName, src => src.CategoryName);

            config.NewConfig<ProductForCreatingDto, Product>()
                .Map(dest => dest.ProductName, src => src.ProductName)
                .Map(dest => dest.Price, src => src.Price)
                .Map(dest => dest.Quantity, src => src.Quantity)
                .Map(dest => dest.CategoryId, src => src.CategoryId)
                .Map(dest => dest.SupplierId, src => src.SupplierId);


            config.NewConfig<Product, ProductForGettingDto>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.ProductName, src => src.ProductName)
                .Map(dest => dest.Price, src => src.Price)
                .Map(dest => dest.Category, src => src.Category);


            config.NewConfig<Product, ProductListForGettingDto>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.ProductName, src => src.ProductName)
                .Map(dest => dest.Price, src => src.Price);


            config.NewConfig<ProductForUpdatingDto, Product>()
                .Map(dest => dest.ProductName, src => src.ProductName)
                .Map(dest => dest.Price, src => src.Price)
                .Map(dest => dest.Quantity, src => src.Quantity)
                .Map(dest => dest.CategoryId, src => src.CategoryId)
                .Map(dest => dest.SupplierId, src => src.SupplierId);


            config.NewConfig<Supplier, SupplierForGettingDto>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.SupplierName, src => src.SupplierName);

            config.NewConfig<SupplierForCreatingDto, Supplier>()
                .Map(dest => dest.SupplierName, src => src.SupplierName);

            config.NewConfig<SupplierForUpdatingDto, Supplier>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.SupplierName, src => src.SupplierName);
        }
    }
}
