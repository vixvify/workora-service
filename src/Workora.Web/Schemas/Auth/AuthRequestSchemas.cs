using System.ComponentModel.DataAnnotations;
using Workora.Application.Auth.Validation;
using Workora.Application.Common.Validation;

namespace Workora.Web.Schemas.Auth;

public sealed record RegisterRequest(
    [Required, StringLength(AuthValueSchemas.DisplayNameMaxLength), CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateName))]
    string Name,
    [Required, StringLength(EmailAddressSchema.MaxLength),
     CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateEmail))]
    string Email,
    [Required, StringLength(AuthValueSchemas.PasswordMaxLength), CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidatePassword))]
    string Password);

public sealed record LoginRequest(
    [Required, StringLength(EmailAddressSchema.MaxLength),
     CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateEmail))]
    string Email,
    [Required, StringLength(AuthValueSchemas.PasswordMaxLength)] string Password);

public sealed record GoogleStartRequest([Required, StringLength(AuthValueSchemas.RedirectUriMaxLength)] string RedirectUri);

public sealed record GoogleCallbackRequest(
    [Required, StringLength(AuthValueSchemas.GoogleCodeMaxLength)] string Code,
    [Required, CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateToken))]
    string State,
    [Required, CustomValidation(typeof(AuthRequestRules), nameof(AuthRequestRules.ValidateToken))]
    string Transaction,
    [Required, StringLength(AuthValueSchemas.RedirectUriMaxLength)] string RedirectUri);

public static class AuthRequestRules
{
    public static ValidationResult? ValidateName(string? value) =>
        value is null || AuthValueSchemas.IsDisplayName(value)
            ? ValidationResult.Success : new("Enter a name with 2 to 100 characters and no control characters.");

    public static ValidationResult? ValidatePassword(string? value) =>
        value is null || AuthValueSchemas.IsRegistrationPassword(value)
            ? ValidationResult.Success
            : new($"Password must be between {AuthValueSchemas.RegistrationPasswordMinLength} and {AuthValueSchemas.RegistrationPasswordMaxLength} characters.");

    public static ValidationResult? ValidateEmail(string? value) =>
        value is null || AuthValueSchemas.IsEmail(value)
            ? ValidationResult.Success : new("Enter a valid email address.");

    public static ValidationResult? ValidateToken(string? value) =>
        value is null || AuthValueSchemas.IsToken(value)
            ? ValidationResult.Success : new("Enter a valid URL-safe token.");
}
