namespace ML.ResponseTimeTracker.Web.Configuration;

public class UiOptions
{
    // Refresh interval for the UI in milliseconds (default 1 second)
    public TimeSpan RefreshInterval { get; set; } = TimeSpan.FromSeconds(1);

    // Whether to log debug information to the console (default false)
    public bool LogDebugInfo { get; set; } = false;

    /// <summary>
    /// Threshold in milliseconds below which response times are considered "green" (good).
    /// </summary>
    public int ThresholdGreenMs { get; set; } = 50;

    /// <summary>
    /// Threshold in milliseconds below which response times are considered "blue".
    /// Values between ThresholdGreenMs (inclusive) and ThresholdBlueMs are blue.
    /// </summary>
    public int ThresholdBlueMs { get; set; } = 100;

    /// <summary>
    /// Threshold in milliseconds below which response times are considered "orange" (warning).
    /// Values equal to or above this threshold are considered "violet" (slow).
    /// </summary>
    public int ThresholdOrangeMs { get; set; } = 500;
}
