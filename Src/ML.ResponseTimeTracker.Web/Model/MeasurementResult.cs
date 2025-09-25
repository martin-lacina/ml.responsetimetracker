namespace ML.ResponseTimeTracker.Web.Model;

public record MeasurementResult(DateTime Timestamp, bool IsReachable, long ResponseTimeMs);
