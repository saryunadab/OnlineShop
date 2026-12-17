using Microsoft.EntityFrameworkCore;
using OnlineShop.Domain.Entities;
using OnlineShop.Domain.Repositories.Abstractions;

namespace OnlineShop.Infrastructure.EntityFramework.Repositories;

public class OrderRepository(OnlineShopDbContext context) : IOrderRepository
{
    // Агрегат всегда загружается целиком: заказ вместе с позициями (адрес доставки загружается как owned type)
    private IQueryable<Order> Orders => context.Orders.Include(o => o.Items);

    public async Task<IEnumerable<Order>> GetAllAsync(CancellationToken cancellationToken, bool asNoTracking = false)
    {
        var query = Orders;
        if (asNoTracking) query = query.AsNoTracking();
        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task<IEnumerable<Order>> GetByCustomerIdAsync(
        Guid customerId, CancellationToken cancellationToken, bool asNoTracking = false)
    {
        var query = Orders.Where(o => o.CustomerId == customerId);
        if (asNoTracking) query = query.AsNoTracking();
        return await query.OrderByDescending(o => o.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<Order?> AddAsync(Order entity, CancellationToken cancellationToken)
    {
        var entry = await context.Orders.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return entry.Entity;
    }

    public async Task<bool> UpdateAsync(Order entity, CancellationToken cancellationToken)
    {
        // Заказ, загруженный через этот же контекст, уже отслеживается, и EF сам найдёт изменения
        // (в том числе новые и удалённые позиции). Update нужен только для отсоединённых заказов.
        if (context.Entry(entity).State == EntityState.Detached)
            context.Orders.Update(entity);

        // Если ничего не изменилось (например, адрес тот же), это не ошибка
        await context.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Order entity, CancellationToken cancellationToken)
    {
        context.Orders.Remove(entity);
        return await context.SaveChangesAsync(cancellationToken) > 0;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken);
        if (entity is null) return false;
        return await DeleteAsync(entity, cancellationToken);
    }
}
