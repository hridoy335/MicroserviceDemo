using Ordering.Domain.Models;
using EF.Core.Repository.Interface.Repository;

namespace Ordering.Application.Contacts.Persistence
{
    public interface IOrderRepository : ICommonRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserName(string userName);
    }
}
