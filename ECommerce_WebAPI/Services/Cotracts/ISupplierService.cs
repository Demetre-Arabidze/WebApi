using ECommerce_WebAPI.Models.Supplier;

namespace ECommerce_WebAPI.Services.Cotracts
{
    public interface ISupplierService
    {
        Task<int> CreateSupplierAsync(SupplierForCreatingDto request);
        Task<IEnumerable<SupplierForGettingDto>> GetAllSuppliersAsync();
        Task<SupplierForGettingDto?> GetSupplierByIdAsync(Guid id);
        Task<int> UpdateSupplierAsync(SupplierForUpdatingDto request);
        Task<int> DeleteSupplierAsync(Guid id);
    }
}
