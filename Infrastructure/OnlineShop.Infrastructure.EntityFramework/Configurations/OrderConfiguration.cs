using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OnlineShop.Domain.Entities;
using OnlineShop.ValueObjects;

namespace OnlineShop.Infrastructure.EntityFramework.Configurations;

/// <summary>Таблица Orders: корень агрегата. Адрес доставки хранится как owned type в таблице ShippingAddresses.</summary>
public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        // Идентификатор создаётся в домене, не в базе (не автоинкремент)
        builder.Property(o => o.Id).ValueGeneratedNever();

        // Ссылка на другой сервис (User Service): внешнего ключа нет
        builder.Property(o => o.CustomerId).IsRequired();
        builder.HasIndex(o => o.CustomerId);

        builder.Property(o => o.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(o => o.Currency)
            .HasConversion(v => v.Value, v => new Currency(v))
            .HasMaxLength(3)
            .IsFixedLength()
            .IsRequired();

        builder.Property(o => o.TotalAmount)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.SubmittedAt);
        builder.Property(o => o.PaidAt);
        builder.Property(o => o.ShippedAt);
        builder.Property(o => o.CancelledAt);
        builder.Property(o => o.RefundedAt);

        builder.OwnsOne(o => o.ShippingAddress, address =>
        {
            address.ToTable("ShippingAddresses");
            address.WithOwner().HasForeignKey("OrderId");

            // Технический идентификатор только для базы
            address.Property<Guid>("Id");
            address.HasKey("Id");

            address.Property(a => a.Street).HasMaxLength(200).IsRequired();
            address.Property(a => a.City).HasMaxLength(100).IsRequired();
            address.Property(a => a.ZipCode).HasMaxLength(20).IsRequired();
            address.Property(a => a.Country).HasMaxLength(100).IsRequired();
        });

        builder.HasMany(o => o.Items)
            .WithOne()
            .HasForeignKey("OrderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
