using FluentValidation;

namespace EnterpriseApi.Application.Common;

/// <summary>
/// Helper for validating requests using FluentValidation.
/// </summary>
public static class ValidationHelper
{
    /// <summary>Validates a request and throws ValidationException on failure.</summary>
    public static async Task ValidateAsync<T>(IValidator<T> validator, T request, CancellationToken ct = default)
    {
        var result = await validator.ValidateAsync(request, ct);
        if (!result.IsValid)
        {
            throw new ValidationException(result.Errors);
        }
    }
}
