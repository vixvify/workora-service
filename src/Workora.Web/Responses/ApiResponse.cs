using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Workora.Web.Responses;

public sealed record ApiSuccessResponse<T>(
    bool Success,
    int Status,
    string StatusCode,
    T Data,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Message = null);

public sealed record ApiErrorField(
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Field,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Code,
    string Message);

public sealed record ApiErrorResponse(
    bool Success,
    int Status,
    string StatusCode,
    string Error,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    string? Message = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    IReadOnlyList<ApiErrorField>? Errors = null);

public static class ApiResponses
{
    public static ApiSuccessResponse<T> Success<T>(
        T data,
        int status = StatusCodes.Status200OK,
        string? statusCode = null,
        string? message = null) =>
        new(
            true,
            status,
            statusCode ?? (status == StatusCodes.Status201Created ? "CREATED" : "SUCCESS"),
            data,
            message);

    public static ApiErrorResponse ErrorBody(
        int status,
        string statusCode,
        string error,
        string? message = null,
        IReadOnlyList<ApiErrorField>? errors = null) =>
        new(false, status, statusCode, error, message ?? error, errors);

    public static ObjectResult Error(
        int status,
        string statusCode,
        string error,
        string? message = null,
        IReadOnlyList<ApiErrorField>? errors = null) =>
        new(ErrorBody(status, statusCode, error, message, errors)) { StatusCode = status };

    public static ObjectResult NotFound(
        string message = "Resource was not found.",
        string statusCode = "NOT_FOUND") =>
        Error(StatusCodes.Status404NotFound, statusCode, "Not Found", message);
}
