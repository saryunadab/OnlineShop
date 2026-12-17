using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Repositories.Abstractions.Base;

namespace OnlineShop.Domain.Repositories.Abstractions;

public interface IOrderRepository : IRepository<Order, Guid>
{
    /// <summary>Заказы покупателя (вместе с позициями), от новых к старым.</summary>
    Task<IEnumerable<Order>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken, bool asNoTracking = false);
}
