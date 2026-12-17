using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class UnitPricePresentationValidator : AbstractValidator<decimal>
    {
        public UnitPricePresentationValidator()
        {
            RuleFor(x => x)
                .GreaterThan(0m)
                .LessThanOrEqualTo(MoneyValidator.MaxValue)
                .Must(price => decimal.Round(price, MoneyValidator.MaxDecimalPlaces) == price)
                .WithMessage($"Price must have at most {MoneyValidator.MaxDecimalPlaces} decimal places.");
        }
    }
}
