using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Models.Supplier;
using ECommerce_WebAPI.Repository.Contracts;
using ECommerce_WebAPI.Services.Cotracts;
using MapsterMapper;

namespace ECommerce_WebAPI.Services
{
    public class SupplierService(ISupplierRepository supplierRepository, IMapper mapper) : ISupplierService
    {
        public async Task<int> CreateSupplierAsync(SupplierForCreatingDto request)
        {
            var supplier = mapper.Map<Supplier>(request);

            await supplierRepository.AddAsync(supplier);
            return await supplierRepository.SaveAsync();
        }

        public async Task<IEnumerable<SupplierForGettingDto>> GetAllSuppliersAsync()
        {
            var suppliers = (await supplierRepository.GetAllAsync()).Items;

            return mapper.Map<IEnumerable<SupplierForGettingDto>>(suppliers);
        }

        public async Task<SupplierForGettingDto?> GetSupplierByIdAsync(Guid id)
        {
            var supplier = await supplierRepository.GetAsync(s => s.Id == id);

            if (supplier is null)
                return null;

            return mapper.Map<SupplierForGettingDto>(supplier);
        }

        public async Task<int> UpdateSupplierAsync(SupplierForUpdatingDto request)
        {
            var supplier = await supplierRepository.GetAsync(s => s.Id == request.Id);

            if (supplier is null)
                return 0;

            supplier.SupplierName = request.SupplierName;

            supplierRepository.Update(supplier);
            return await supplierRepository.SaveAsync();
        }

        public async Task<int> DeleteSupplierAsync(Guid id)
        {
            var supplier = await supplierRepository.GetAsync(s => s.Id == id);

            if (supplier is null)
                return 0;

            supplierRepository.Remove(supplier);
            return await supplierRepository.SaveAsync();
        }
    }
}
