using AutoMapper;
using OnlineShop.Application.Models.Order;
using OnlineShop.WebHost.Requests.Order;
using OnlineShop.WebHost.Responses.Order;

namespace OnlineShop.WebHost.Mapping
{
    public class PresentationProfile : Profile
    {
        public PresentationProfile()
        {
            // Модели приложения в ответы API
            CreateMap<ShippingAddressModel, ShippingAddressResponse>();
            CreateMap<OrderItemModel, OrderItemResponse>();
            CreateMap<OrderModel, OrderShortResponse>();
            CreateMap<OrderModel, OrderDetailedResponse>();
            CreateMap<OrderStatusModel, OrderStatusResponse>();

            // Запросы API в модели приложения (идентификаторы покупателя и заказа берутся из адреса
            // запроса, поэтому модель добавления товара контроллер собирает сам)
            CreateMap<ShippingAddressRequest, ShippingAddressModel>();
        }
    }
}
