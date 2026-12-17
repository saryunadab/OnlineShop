using OnlineShop.Domain.Exceptions;
using OnlineShop.ValueObjects.Exceptions;

namespace OnlineShop.WebHost.Extensions;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (status, message) = exception switch
        {
            // 404: в заказе нет такого товара
            OrderItemNotFoundException e             => (StatusCodes.Status404NotFound, e.Message),

            // 409: действие запрещено правилами заказа в его текущем состоянии
            OrderNotEditableException e              => (StatusCodes.Status409Conflict, e.Message),
            EmptyOrderException e                    => (StatusCodes.Status409Conflict, e.Message),
            ShippingAddressRequiredException e       => (StatusCodes.Status409Conflict, e.Message),
            OrderCannotBeCancelledException e        => (StatusCodes.Status409Conflict, e.Message),
            OrderNotSubmittedException e             => (StatusCodes.Status409Conflict, e.Message),
            InvalidOrderStatusTransitionException e  => (StatusCodes.Status409Conflict, e.Message),

            // 400: некорректные входные данные
            ArgumentNullValueException e             => (StatusCodes.Status400BadRequest, e.Message),
            ArgumentEmptyGuidException e             => (StatusCodes.Status400BadRequest, e.Message),
            ArgumentNullOrWhiteSpaceException e      => (StatusCodes.Status400BadRequest, e.Message),
            ArgumentLongValueException e             => (StatusCodes.Status400BadRequest, e.Message),
            ArgumentOutOfRangeValueException e       => (StatusCodes.Status400BadRequest, e.Message),
            InvalidMoneyAmountException e            => (StatusCodes.Status400BadRequest, e.Message),
            UnsupportedCurrencyException e           => (StatusCodes.Status400BadRequest, e.Message),

            _                                        => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;
        return context.Response.WriteAsJsonAsync(new { error = message });
    }
}
