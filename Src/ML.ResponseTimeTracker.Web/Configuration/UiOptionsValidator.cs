using System;
using Microsoft.Extensions.Options;

namespace ML.ResponseTimeTracker.Web.Configuration;

public class UiOptionsValidator : IValidateOptions<UiOptions>
{
    public ValidateOptionsResult Validate(string? name, UiOptions options)
    {
        if (options.RefreshInterval < TimeSpan.FromSeconds(1))
        {
            return ValidateOptionsResult.Fail("Ui:RefreshInterval must be at least 1 second.");
        }

        return ValidateOptionsResult.Success;
    }
}
