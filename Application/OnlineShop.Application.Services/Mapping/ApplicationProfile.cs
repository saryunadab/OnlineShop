using AutoMapper;
using OnlineShop.Application.Models.Order;
using OnlineShop.Domain.Entities;
using OnlineShop.ValueObjects;

namespace OnlineShop.Application.Services.Mapping;

public class ApplicationProfile : Profile
{
    public ApplicationProfile()
    {
        CreateMap<ShippingAddress, ShippingAddressModel>();

        CreateMap<OrderItem, OrderItemModel>()
            .ForCtorParam(nameof(OrderItemModel.ProductName), opt => opt.MapFrom(src => src.ProductName.Value))
            .ForCtorParam(nameof(OrderItemModel.UnitPrice), opt => opt.MapFrom(src => src.UnitPrice.Value))
            .ForCtorParam(nameof(OrderItemModel.Quantity), opt => opt.MapFrom(src => src.Quantity.Value));

        CreateMap<Order, OrderModel>()
            .ForCtorParam(nameof(OrderModel.Status), opt => opt.MapFrom(src => src.Status.ToString()))
            .ForCtorParam(nameof(OrderModel.Currency), opt => opt.MapFrom(src => src.Currency.Value));

        CreateMap<Order, OrderStatusModel>()
            .ForCtorParam(nameof(OrderStatusModel.OrderId), opt => opt.MapFrom(src => src.Id))
            .ForCtorParam(nameof(OrderStatusModel.Status), opt => opt.MapFrom(src => src.Status.ToString()));
    }
}
