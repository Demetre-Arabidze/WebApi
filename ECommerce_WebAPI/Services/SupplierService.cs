using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Exceptions;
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
            if (request is null)
                throw new BadRequestException("Request cannot be null");

            if (string.IsNullOrWhiteSpace(request.SupplierName))
                throw new BadRequestException("Supplier name is required");

            if (request.SupplierName.Length > 100)
                throw new BadRequestException("Supplier name cannot exceed 100 characters");

            var exists = await supplierRepository.ExistsAsync(
                s => s.SupplierName == request.SupplierName);

            if (exists)
                throw new ConflictException("Supplier already exists");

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
            if (id == Guid.Empty)
                throw new BadRequestException("Supplier id is required");

            var supplier = await supplierRepository.GetAsync(s => s.Id == id);

            if (supplier is null)
                throw new NotFoundException($"Supplier with id {id} not found");

            return mapper.Map<SupplierForGettingDto>(supplier);
        }

        public async Task<int> UpdateSupplierAsync(SupplierForUpdatingDto request)
        {
            if (request is null)
                throw new BadRequestException("Request cannot be null");

            if (request.Id == Guid.Empty)
                throw new BadRequestException("Supplier id is required");

            if (string.IsNullOrWhiteSpace(request.SupplierName))
                throw new BadRequestException("Supplier name is required");

            var supplier = await supplierRepository.GetAsync(s => s.Id == request.Id);

            if (supplier is null)
                throw new NotFoundException($"Supplier with id {request.Id} not found");

            var exists = await supplierRepository.ExistsAsync(
                s => s.SupplierName == request.SupplierName && s.Id != request.Id);

            if (exists)
                throw new ConflictException("Supplier name already exists");

            supplier.SupplierName = request.SupplierName;

            supplierRepository.Update(supplier);
            return await supplierRepository.SaveAsync();
        }

        public async Task<int> DeleteSupplierAsync(Guid id)
        {
            if (id == Guid.Empty)
                throw new BadRequestException("Supplier id is required");

            var supplier = await supplierRepository.GetAsync(s => s.Id == id);

            if (supplier is null)
                throw new NotFoundException($"Supplier with id {id} not found");

            supplierRepository.Remove(supplier);

            return await supplierRepository.SaveAsync();
        }
    }
}
