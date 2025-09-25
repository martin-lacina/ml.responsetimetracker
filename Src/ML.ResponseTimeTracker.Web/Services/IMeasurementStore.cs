using ML.ResponseTimeTracker.Web.Model;
using System.Collections.Generic;
using System.Threading;

namespace ML.ResponseTimeTracker.Web.Services;

public interface IMeasurementStore
{
    void AddMeasurement(IpAddress ipAddress, MeasurementResult duration);

    IAsyncEnumerable<TrackedIpAddress> GetAllTrackersAsync(CancellationToken cancellationToken = default);
}
