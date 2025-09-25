using System;
using System.Linq;
using Microsoft.Extensions.Options;

namespace ML.ResponseTimeTracker.Web.Configuration;

public class TrackerOptionsValidator : IValidateOptions<TrackerOptions>
{
    public ValidateOptionsResult Validate(string? name, TrackerOptions options)
    {
        if (options == null)
        {
            return ValidateOptionsResult.Fail("Tracker options are required.");
        }

        if (options.IpAddresses == null || !options.IpAddresses.Any())
        {
            return ValidateOptionsResult.Fail("Tracker:IpAddresses must contain at least one IP address.");
        }

        if (options.PingInterval <= TimeSpan.Zero)
        {
            return ValidateOptionsResult.Fail("Tracker:PingInterval must be a positive TimeSpan.");
        }

        if (options.TimeWindow < options.PingInterval)
        {
            return ValidateOptionsResult.Fail("Tracker:TimeWindow must be greater than or equal to PingInterval.");
        }

        return ValidateOptionsResult.Success;
    }
}
