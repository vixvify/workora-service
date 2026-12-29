using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;
using Workora.Application.Common.Errors;

namespace Workora.Web.Responses;

internal static class ApiErrors
{
    internal static ApiErrorResponse FromException(Exception? exception)
    {
        if (exception is not ModuleException error)
            return FromStatus(StatusCodes.Status500InternalServerError);

        var status = error.Kind switch
        {
            ErrorKind.InvalidInput => StatusCodes.Status400BadRequest,
            ErrorKind.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorKind.NotFound => StatusCodes.Status404NotFound,
            ErrorKind.Conflict => StatusCodes.Status409Conflict,
            ErrorKind.Unavailable => StatusCodes.Status503ServiceUnavailable,
            _ => StatusCodes.Status500InternalServerError
        };
        return status == StatusCodes.Status500InternalServerError
            ? FromStatus(status)
            : ApiResponses.ErrorBody(status, error.Code, ReasonPhrases.GetReasonPhrase(status), error.Message);
    }

    internal static ApiErrorResponse FromStatus(int status)
    {
        var (code, message) = status switch
        {
            StatusCodes.Status401Unauthorized => ("UNAUTHORIZED", null),
            StatusCodes.Status403Forbidden => ("FORBIDDEN", null),
            StatusCodes.Status404NotFound => ("NOT_FOUND", null),
            StatusCodes.Status429TooManyRequests => ("RATE_LIMITED", "Too many requests. Please try again later."),
            StatusCodes.Status500InternalServerError => ("INTERNAL_ERROR", "An unexpected error occurred."),
            _ => ("HTTP_ERROR", null)
        };
        return ApiResponses.ErrorBody(status, code, ReasonPhrases.GetReasonPhrase(status), message);
    }

    internal static ApiErrorResponse Validation(IReadOnlyList<ApiErrorField> errors) =>
        ApiResponses.ErrorBody(StatusCodes.Status400BadRequest, ModuleException.ValidationCode,
            "Validation Failed", "One or more validation errors occurred.", errors);
}
