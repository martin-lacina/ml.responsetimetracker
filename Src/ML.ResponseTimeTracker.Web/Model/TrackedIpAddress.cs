using ML.ResponseTimeTracker.Web.Model;

namespace ML.ResponseTimeTracker.Web;

public record TrackedIpAddress(IpAddress IpAddress)
{
    public SortedList<MeasurementResult, MeasurementResult> PingResults { get; } = new SortedList<MeasurementResult, MeasurementResult>(MeasurementResultComparer.Instance.Value);

    private class MeasurementResultComparer : IComparer<MeasurementResult>
    {
        public static Lazy<MeasurementResultComparer> Instance { get; } = new Lazy<MeasurementResultComparer>(() => new MeasurementResultComparer());

        public int Compare(MeasurementResult? x, MeasurementResult? y)
        {
            if (x is null && y is null) return 0;
            if (x is null) return -1;
            if (y is null) return 1;
            return x.Timestamp.CompareTo(y.Timestamp);
        }
    }
}
