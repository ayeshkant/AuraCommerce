using AuraCommerce.Orders.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace AuraCommerce.Orders.Api
{
    public class OrderExceptionHandler(IProblemDetailsService problemDetails,
    ILogger<OrderExceptionHandler> logger) : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
        {
            int status;
            if (exception is CatalogUnavailableException) status = StatusCodes.Status503ServiceUnavailable;
            else if (exception is OrderConcurrencyException) status = StatusCodes.Status409Conflict;
            else return false;   // anything else stays a 500

            logger.LogWarning(exception, "Request failed with status {Status}", status);

            context.Response.StatusCode = status;
            return await problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = context,
                ProblemDetails = { Status = status, Detail = exception.Message }
            });
        }
    }
}
