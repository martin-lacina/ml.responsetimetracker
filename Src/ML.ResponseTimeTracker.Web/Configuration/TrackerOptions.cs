using System;
using System.Collections.Generic;
using ML.ResponseTimeTracker.Web.Model;

namespace ML.ResponseTimeTracker.Web.Configuration;

public class TrackerOptions
{
    // List of IP addresses to track (address + display name)
    public List<IpAddress> IpAddresses { get; set; } = new List<IpAddress>();

    // Interval between pings (default 1 second)
    public TimeSpan PingInterval { get; set; } = TimeSpan.FromSeconds(1);

    // Time window for graphs (default 10 minutes)
    public TimeSpan TimeWindow { get; set; } = TimeSpan.FromMinutes(10);

    public long MaxDataPoints => (long)(TimeWindow.TotalSeconds / PingInterval.TotalSeconds);
}
