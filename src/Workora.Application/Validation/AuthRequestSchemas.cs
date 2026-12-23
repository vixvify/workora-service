using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Workora.Application.Validation;

public sealed record RegisterRequest(
    [Required, StringLength(PortalValueSchemas.DisplayNameMaxLength), CustomValidation(typeof(RegistrationRules), nameof(RegistrationRules.ValidateName))]
    string Name,
    [Required, StringLength(PortalValueSchemas.EmailMaxLength),
     CustomValidation(typeof(PortalValueSchemas), nameof(PortalValueSchemas.ValidateEmail))]
    string Email,
    [Required, StringLength(256), CustomValidation(typeof(RegistrationRules), nameof(RegistrationRules.ValidatePassword))]
    string Password);

public sealed record LoginRequest(
    [Required, StringLength(PortalValueSchemas.EmailMaxLength),
     CustomValidation(typeof(PortalValueSchemas), nameof(PortalValueSchemas.ValidateEmail))]
    string Email,
    [Required, StringLength(256)] string Password);

public sealed record GoogleStartRequest([Required, StringLength(2048)] string RedirectUri);

public sealed record GoogleCallbackRequest(
    [Required, StringLength(4096)] string Code,
    [Required, CustomValidation(typeof(PortalValueSchemas), nameof(PortalValueSchemas.ValidateToken))]
    string State,
    [Required, CustomValidation(typeof(PortalValueSchemas), nameof(PortalValueSchemas.ValidateToken))]
    string Transaction,
    [Required, StringLength(2048)] string RedirectUri);

public static class RegistrationRules
{
    public static ValidationResult? ValidateName(string? value) =>
        value is null || value.Trim().Length >= 2 ? ValidationResult.Success : new("Name must have at least 2 characters.");

    public static ValidationResult? ValidatePassword(string? value) =>
        value is null || value.EnumerateRunes().Count() is >= 15 and <= 128
            ? ValidationResult.Success : new("Password must have between 15 and 128 characters.");
}
