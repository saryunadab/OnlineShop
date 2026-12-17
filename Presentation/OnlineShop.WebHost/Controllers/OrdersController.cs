using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Models.Order;
using OnlineShop.Application.Services.Abstractions;
using OnlineShop.WebHost.Requests.Order;
using OnlineShop.WebHost.Responses.Order;

namespace OnlineShop.WebHost.Controllers
{
    /// <summary>Заказы покупателя. Идентификатор покупателя указывается в адресе (авторизации в сервисе нет).</summary>
    [ApiController]
    [Route("api/v1/customers/{customerId:guid}/orders")]
    public class OrdersController(IOrdersApplicationService ordersApplicationService,
                                  IMapper mapper) : ControllerBase
    {
        /// <summary>Создать новый пустой заказ (идентификатор генерируется).</summary>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
        public async Task<IActionResult> CreateOrder(Guid customerId, CreateOrderRequest request, CancellationToken cancellationToken)
        {
            var order = await ordersApplicationService.CreateOrderAsync(
                new CreateOrderModel(customerId, request.Currency), cancellationToken);
            if (order is null)
                return BadRequest("Order can not be created");

            var response = mapper.Map<OrderDetailedResponse>(order);
            return CreatedAtAction(nameof(GetOrderById), new { customerId, orderId = response.Id }, response);
        }

        /// <summary>Посмотреть все свои заказы. С параметром onlySubmitted показываются только оформленные.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<OrderShortResponse>))]
        public async Task<IActionResult> GetCustomerOrders(Guid customerId, [FromQuery] bool onlySubmitted, CancellationToken cancellationToken)
        {
            var orders = await ordersApplicationService.GetCustomerOrdersAsync(customerId, onlySubmitted, cancellationToken);
            return Ok(mapper.Map<IEnumerable<OrderShortResponse>>(orders));
        }

        [HttpGet("{orderId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        public async Task<IActionResult> GetOrderById(Guid customerId, Guid orderId, CancellationToken cancellationToken)
        {
            var order = await ordersApplicationService.GetOrderAsync(customerId, orderId, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Добавить товар. Нельзя, если заказ уже оформлен.</summary>
        [HttpPost("{orderId:guid}/items")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AddItem(Guid customerId, Guid orderId, AddOrderItemRequest request, CancellationToken cancellationToken)
        {
            var model = new AddOrderItemModel(
                customerId, orderId, request.ProductId, request.ProductName, request.UnitPrice, request.Quantity);

            var order = await ordersApplicationService.AddItemAsync(model, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Удалить товар из заказа. Товар должен быть в заказе, заказ не должен быть оформлен.</summary>
        [HttpDelete("{orderId:guid}/items/{productId:guid}")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> RemoveItem(Guid customerId, Guid orderId, Guid productId, CancellationToken cancellationToken)
        {
            var order = await ordersApplicationService.RemoveItemAsync(customerId, orderId, productId, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Указать адрес доставки (можно выбрать один из прежних адресов, см. shipping-addresses).</summary>
        [HttpPut("{orderId:guid}/shipping-address")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> SetShippingAddress(Guid customerId, Guid orderId, ShippingAddressRequest request, CancellationToken cancellationToken)
        {
            var address = mapper.Map<ShippingAddressModel>(request);
            var order = await ordersApplicationService.SetShippingAddressAsync(customerId, orderId, address, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Оформить заказ. Корзина должна быть не пустой, адрес доставки указан.</summary>
        [HttpPost("{orderId:guid}/submit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> SubmitOrder(Guid customerId, Guid orderId, CancellationToken cancellationToken)
        {
            var order = await ordersApplicationService.SubmitOrderAsync(customerId, orderId, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Отменить заказ. Можно, если заказ в ожидании (Pending) или оформлен (Submitted).</summary>
        [HttpPost("{orderId:guid}/cancel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderDetailedResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CancelOrder(Guid customerId, Guid orderId, CancellationToken cancellationToken)
        {
            var order = await ordersApplicationService.CancelOrderAsync(customerId, orderId, cancellationToken);
            return order is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderDetailedResponse>(order));
        }

        /// <summary>Посмотреть статус заказа. Доступно, только если заказ был оформлен.</summary>
        [HttpGet("{orderId:guid}/status")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(OrderStatusResponse))]
        [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> GetOrderStatus(Guid customerId, Guid orderId, CancellationToken cancellationToken)
        {
            var status = await ordersApplicationService.GetOrderStatusAsync(customerId, orderId, cancellationToken);
            return status is null ? NotFound(OrderNotFound(customerId, orderId)) : Ok(mapper.Map<OrderStatusResponse>(status));
        }

        private static string OrderNotFound(Guid customerId, Guid orderId)
            => $"Order with id:{orderId} of customer with id:{customerId} not found";
    }
}
