using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Middlewares;

public sealed class GlobalExceptionMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "validation_failed",
                details = validationException.Errors.Select(x => x.ErrorMessage)
            });
        }
        catch (Exception exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(new
            {
                error = "unexpected_error",
                message = exception.Message
            });
        }
    }
}
