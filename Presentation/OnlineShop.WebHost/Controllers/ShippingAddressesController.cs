using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Services.Abstractions;
using OnlineShop.WebHost.Responses.Order;

namespace OnlineShop.WebHost.Controllers
{
    [ApiController]
    [Route("api/v1/customers/{customerId:guid}/shipping-addresses")]
    public class ShippingAddressesController(IOrdersApplicationService ordersApplicationService,
                                             IMapper mapper) : ControllerBase
    {
        /// <summary>Адреса доставки из прежних заказов покупателя (без повторов), чтобы выбрать один из них.</summary>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ShippingAddressResponse>))]
        public async Task<IActionResult> GetPreviousAddresses(Guid customerId, CancellationToken cancellationToken)
        {
            var addresses = await ordersApplicationService.GetPreviousAddressesAsync(customerId, cancellationToken);
            return Ok(mapper.Map<IEnumerable<ShippingAddressResponse>>(addresses));
        }
    }
}
