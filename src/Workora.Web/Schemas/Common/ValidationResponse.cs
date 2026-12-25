using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Workora.Web.Responses;

namespace Workora.Web.Schemas.Common;

internal static class ValidationResponse
{
    internal static IActionResult FromModelState(ActionContext context)
    {
        var errors = context.ModelState
            .Where(entry => entry.Value?.Errors.Count > 0)
            .SelectMany(entry => entry.Value!.Errors.Select(error =>
                new ApiErrorField(
                    string.IsNullOrEmpty(entry.Key) ? null : entry.Key,
                    "INVALID_INPUT",
                    string.IsNullOrEmpty(error.ErrorMessage) ? "Invalid input." : error.ErrorMessage)))
            .ToArray();

        return new BadRequestObjectResult(ApiResponses.ErrorBody(
            StatusCodes.Status400BadRequest,
            "VALIDATION_ERROR",
            "Validation Failed",
            "One or more validation errors occurred.",
            errors));
    }
}
