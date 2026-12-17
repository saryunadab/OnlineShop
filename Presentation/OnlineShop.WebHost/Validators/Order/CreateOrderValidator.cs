using FluentValidation;
using OnlineShop.WebHost.Requests.Order;
using OnlineShop.WebHost.Validators.Base;

namespace OnlineShop.WebHost.Validators.Order
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderRequest>
    {
        public CreateOrderValidator()
        {
            // Валюта необязательна: если не указана, используется RUB
            RuleFor(order => order.Currency!)
                .SetValidator(new CurrencyPresentationValidator())
                .When(order => order.Currency is not null);
        }
    }
}
