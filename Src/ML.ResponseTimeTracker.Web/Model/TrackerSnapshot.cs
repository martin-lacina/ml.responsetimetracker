using System.Collections.Generic;

namespace ML.ResponseTimeTracker.Web.Model;

public record TrackerSnapshot(
    IpAddress Ip,
    long? LastResponseTimeMs,
    double AvgResponseTimeMs,
    double Availability,
    List<MeasurementResult> Samples
);
