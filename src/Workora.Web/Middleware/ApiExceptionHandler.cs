using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Workora.Application.Common.Errors;
using Workora.Web.Responses;

namespace Workora.Web.Middleware;

internal static class ApiExceptionHandler
{
    internal static Task WriteAsync(HttpContext context)
    {
        if (context.Features.Get<IExceptionHandlerFeature>()?.Error is ModuleException error)
        {
            var status = error.Kind switch
            {
                ErrorKind.InvalidInput => StatusCodes.Status400BadRequest,
                ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorKind.NotFound => StatusCodes.Status404NotFound,
                ErrorKind.Conflict => StatusCodes.Status409Conflict,
                ErrorKind.Unavailable => StatusCodes.Status503ServiceUnavailable,
                _ => StatusCodes.Status500InternalServerError
            };
            context.Response.StatusCode = status;
            return context.Response.WriteAsJsonAsync(
                ApiResponses.ErrorBody(status, error.Code, ReasonPhrases.GetReasonPhrase(status), error.Message),
                context.RequestAborted);
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return context.Response.WriteAsJsonAsync(ApiResponses.ErrorBody(
            StatusCodes.Status500InternalServerError, "INTERNAL_ERROR",
            "Internal Server Error", "An unexpected error occurred."), context.RequestAborted);
    }
}
