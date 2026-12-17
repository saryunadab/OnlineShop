using FluentValidation;
using OnlineShop.WebHost.Requests.Order;
using OnlineShop.WebHost.Validators.Base;

namespace OnlineShop.WebHost.Validators.Order
{
    public class AddOrderItemValidator : AbstractValidator<AddOrderItemRequest>
    {
        public AddOrderItemValidator()
        {
            RuleFor(item => item.ProductId)
                .SetValidator(new GuidPresentationValidator());

            RuleFor(item => item.ProductName)
                .SetValidator(new ProductNamePresentationValidator());

            RuleFor(item => item.UnitPrice)
                .SetValidator(new UnitPricePresentationValidator());

            RuleFor(item => item.Quantity)
                .SetValidator(new QuantityPresentationValidator());
        }
    }
}
