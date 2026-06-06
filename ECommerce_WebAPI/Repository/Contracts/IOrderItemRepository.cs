using ECommerce_WebAPI.Data;
using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Repository.Base;

namespace ECommerce_WebAPI.Repository.Contracts
{
    public interface IOrderItemRepository : IRepositoryBase<OrderItem, ApplicationDbContext>
    {
    }
}
