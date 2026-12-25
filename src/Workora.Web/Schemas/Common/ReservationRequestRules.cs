using System.ComponentModel.DataAnnotations;
using Workora.Application.Common.Validation;

namespace Workora.Web.Schemas.Common;

public static class ReservationRequestRules
{
    public static ValidationResult? ValidateDate(DateOnly? value) =>
        value is null || ReservationTimeSchema.IsDate(value.Value)
            ? ValidationResult.Success : new("Date is outside the availability range.");
}
