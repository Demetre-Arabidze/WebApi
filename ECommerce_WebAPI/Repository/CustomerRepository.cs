using ECommerce_WebAPI.Data;
using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Repository.Base;
using ECommerce_WebAPI.Repository.Contracts;

namespace ECommerce_WebAPI.Repository
{
    public class CustomerRepository : RepositoryBase<Customer, ApplicationDbContext>, ICustomerRepository
    {
        public CustomerRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
