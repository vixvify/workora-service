using System.ComponentModel.DataAnnotations;
using System.Text;
using Workora.Application.Auth.Validation;
using Workora.Application.Common.Validation;

namespace Workora.Web.Schemas.Auth;

public sealed record RegisterRequest(
    [Required, StringLength(AuthValueSchemas.DisplayNameMaxLength), CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateName))]
    string Name,
    [Required, StringLength(EmailAddressSchema.MaxLength),
     CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateEmail))]
    string Email,
    [Required, StringLength(256), CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidatePassword))]
    string Password);

public sealed record LoginRequest(
    [Required, StringLength(EmailAddressSchema.MaxLength),
     CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateEmail))]
    string Email,
    [Required, StringLength(256)] string Password);

public sealed record GoogleStartRequest([Required, StringLength(2048)] string RedirectUri);

public sealed record GoogleCallbackRequest(
    [Required, StringLength(4096)] string Code,
    [Required, CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateToken))]
    string State,
    [Required, CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateToken))]
    string Transaction,
    [Required, StringLength(2048)] string RedirectUri);

public static class AuthRequestRules
{
    public static ValidationResult? ValidateName(string? value) =>
        value is null || value.Trim().Length >= 2 ? ValidationResult.Success : new("Name must have at least 2 characters.");

    public static ValidationResult? ValidatePassword(string? value) =>
        value is null || value.EnumerateRunes().Count() is >= 15 and <= 128
            ? ValidationResult.Success : new("Password must have between 15 and 128 characters.");

    public static ValidationResult? ValidateEmail(string? value) =>
        value is null || EmailAddressSchema.IsValid(value.Trim())
            ? ValidationResult.Success : new("Enter a valid email address.");

    public static ValidationResult? ValidateToken(string? value) =>
        value is null || AuthValueSchemas.IsToken(value)
            ? ValidationResult.Success : new("Enter a valid URL-safe token.");
}
