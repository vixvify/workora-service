using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Workora.Web.Responses;

namespace Workora.Web.Middleware;

internal static class ApiExceptionHandler
{
    internal static Task WriteAsync(HttpContext context)
    {
        var error = ApiErrors.FromException(context.Features.Get<IExceptionHandlerFeature>()?.Error);
        context.Response.StatusCode = error.Status;
        return context.Response.WriteAsJsonAsync(error, context.RequestAborted);
    }
}
