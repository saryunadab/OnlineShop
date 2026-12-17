using OnlineShop.ValueObjects;
using OnlineShop.ValueObjects.Validators;
using FluentValidation;

namespace OnlineShop.WebHost.Validators.Base
{
    public class CurrencyPresentationValidator : AbstractValidator<string>
    {
        public CurrencyPresentationValidator()
        {
            RuleFor(x => x)
                .NotNull()
                .NotEmpty()
                .Must(code => CurrencyValidator.Supported.Contains(code))
                .WithMessage($"Currency must be one of: {string.Join(", ", CurrencyValidator.Supported)}.");
        }
    }
}
