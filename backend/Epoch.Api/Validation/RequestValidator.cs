using Epoch.Core.Common;
using FluentValidation;

namespace Epoch.Api.Validation;

public static class RequestValidator
{
    /// <summary>
    /// Runs the registered FluentValidation validator for <typeparamref name="T"/>
    /// and throws a uniform validation AppException on the first failure.
    /// </summary>
    public static async Task ValidateAsync<T>(IValidator<T> validator, T instance)
    {
        var result = await validator.ValidateAsync(instance);
        if (!result.IsValid)
        {
            var message = result.Errors.FirstOrDefault()?.ErrorMessage ?? "Validation failed.";
            throw AppException.Validation(message);
        }
    }
}
