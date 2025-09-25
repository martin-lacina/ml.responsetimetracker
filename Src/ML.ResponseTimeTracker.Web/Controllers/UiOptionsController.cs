using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ML.ResponseTimeTracker.Web.Configuration;

namespace ML.ResponseTimeTracker.Web.Controllers;

[ApiController]
[Route("ui/options")]
public class UiOptionsController : ControllerBase
{
    private readonly UiOptions _options;
    private readonly TrackerOptions _trackerOptions;

    public UiOptionsController(IOptions<UiOptions> options, IOptions<TrackerOptions> trackerOptions)
    {
        _options = options.Value;
        _trackerOptions = trackerOptions.Value;
    }

    [HttpGet]
    public IActionResult Get() => Ok(new {
        refreshInterval = new { totalMilliseconds = _options.RefreshInterval.TotalMilliseconds },
        logDebugInfo = _options.LogDebugInfo,
        thresholdGreenMs = _options.ThresholdGreenMs,
        thresholdBlueMs = _options.ThresholdBlueMs,
        thresholdOrangeMs = _options.ThresholdOrangeMs,
        timeWindow = new {
            totalMilliseconds = _trackerOptions.TimeWindow.TotalMilliseconds,
            human = FormatTimeWindow(_trackerOptions.TimeWindow)
        }
    });

    private static string FormatTimeWindow(TimeSpan ts)
    {
        if (ts.TotalHours >= 1)
        {
            var hours = (int)ts.TotalHours;
            var minutes = ts.Minutes;
            if (minutes > 0) return $"last {hours} hour{(hours > 1 ? "s" : "") } {minutes} minute{(minutes > 1 ? "s" : "")}";
            return $"last {hours} hour{(hours > 1 ? "s" : "")}";
        }
        if (ts.TotalMinutes >= 1)
        {
            var minutes = (int)ts.TotalMinutes;
            return $"last {minutes} minute{(minutes > 1 ? "s" : "")}";
        }
        var seconds = (int)ts.TotalSeconds;
        return $"last {seconds} second{(seconds > 1 ? "s" : "")}";
    }
}
