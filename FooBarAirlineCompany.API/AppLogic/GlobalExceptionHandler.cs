using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FooBarAirlineCompany.API.AppLogic
{
    public class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            var exceptionMessage = exception.Message;
            logger.LogError(
                "Сообщение ошибки: {exceptionMessage}, время получения {time}",
                exceptionMessage, DateTime.UtcNow);

            if (exception is ValidationException)
            {
                var problemDetails = new ValidationProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = $"{exception.Message}",
                    Detail = exceptionMessage
                };
                
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

                return ValueTask.FromResult(true).Result;
            }
            if (exception is KeyNotFoundException)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = $"{exception.Message}",
                    Detail = exceptionMessage
                };
                
                httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

                return ValueTask.FromResult(true).Result;
            }
            else
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Произошла ошибка на сервере",
                    Detail = exceptionMessage
                };
                
                httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
                
                return ValueTask.FromResult(true).Result;
            }
        }
    }
}