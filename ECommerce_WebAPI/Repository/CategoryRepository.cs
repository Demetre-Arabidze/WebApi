using ECommerce_WebAPI.Data;
using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Repository.Base;
using ECommerce_WebAPI.Repository.Contracts;

namespace ECommerce_WebAPI.Repository
{
    public class CategoryRepository : RepositoryBase<Category, ApplicationDbContext>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
