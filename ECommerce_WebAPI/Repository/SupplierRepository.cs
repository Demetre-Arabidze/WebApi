using ECommerce_WebAPI.Data;
using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Repository.Base;
using ECommerce_WebAPI.Repository.Contracts;

namespace ECommerce_WebAPI.Repository
{
    public class SupplierRepository : RepositoryBase<Supplier, ApplicationDbContext>, ISupplierRepository
    {
        public SupplierRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
