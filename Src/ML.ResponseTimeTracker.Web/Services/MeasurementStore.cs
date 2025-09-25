using System.Runtime.CompilerServices;
using Microsoft.Extensions.Options;
using ML.ResponseTimeTracker.Web.Configuration;
using ML.ResponseTimeTracker.Web.Model;

namespace ML.ResponseTimeTracker.Web.Services;

public class MeasurementStore : IMeasurementStore
{
    private readonly Dictionary<IpAddress, TrackedIpAddress> measurements = new();
    private readonly TrackerOptions _options;

    public MeasurementStore(IOptions<TrackerOptions> options)
    {
        _options = options.Value;
    }

    public void AddMeasurement(IpAddress ipAddress, MeasurementResult duration)
    {
        TrackedIpAddress tracker;

        lock (measurements)
        {
            if (!measurements.TryGetValue(ipAddress, out tracker))
            {
                tracker = new TrackedIpAddress(ipAddress);
                measurements[ipAddress] = tracker;
            }
        }

        lock (tracker)
        {
            tracker.PingResults[duration] = duration;
            CleanupTracker(tracker);
        }
    }

    private void CleanupTracker(TrackedIpAddress tracker)
    {
        // Ensure we do not exceed max data points
        while (tracker.PingResults.Count > _options.MaxDataPoints)
        {
            tracker.PingResults.RemoveAt(0);
        }

        // Remove old data points outside the time window
        var cutoff = DateTime.UtcNow - _options.TimeWindow;

        while (tracker.PingResults.Count > 0 && tracker.PingResults.Values[0].Timestamp < cutoff)
        {
            tracker.PingResults.RemoveAt(0);
        }
    }

    public async IAsyncEnumerable<TrackedIpAddress> GetAllTrackersAsync([EnumeratorCancellation] CancellationToken cancellationToken)
    {
        await Task.Yield();

        List<TrackedIpAddress> snapshot;

        lock (measurements)
        {
            snapshot = measurements.Values.ToList();
        }

        foreach (var tracker in snapshot)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return tracker;
        }
    }
}