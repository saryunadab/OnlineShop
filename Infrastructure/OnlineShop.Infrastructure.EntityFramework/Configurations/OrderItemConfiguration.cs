using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;
using OnlineShop.ValueObjects;

namespace OnlineShop.Infrastructure.EntityFramework.Configurations;

/// <summary>Таблица OrderItems: позиции заказа. Связь с Orders через внешний ключ OrderId, с товарами внешнего ключа нет.</summary>
public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();

        // ProductId: товар находится в другом сервисе, внешнего ключа нет
        builder.Property(i => i.ProductId).IsRequired();

        // Копии данных товара на момент заказа
        builder.Property(i => i.ProductName)
            .HasConversion(v => v.Value, v => new ProductName(v))
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(i => i.UnitPrice)
            .HasConversion(v => v.Value, v => new Money(v))
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(i => i.Quantity)
            .HasConversion(v => v.Value, v => new Quantity(v))
            .IsRequired();

        // Вычисляемое свойство (цена, умноженная на количество), в таблице не хранится
        builder.Ignore(i => i.TotalPrice);

        // Один и тот же товар в заказе только одной позицией
        builder.HasIndex("OrderId", "ProductId").IsUnique();
    }
}
