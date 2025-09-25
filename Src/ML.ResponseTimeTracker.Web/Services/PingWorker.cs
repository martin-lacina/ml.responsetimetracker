using System;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ML.ResponseTimeTracker.Web.Configuration;
using ML.ResponseTimeTracker.Web.Hubs;
using ML.ResponseTimeTracker.Web.Model;

namespace ML.ResponseTimeTracker.Web.Services
{
    public class PingWorker : BackgroundService
    {
        private readonly ILogger<PingWorker> _logger;
        private readonly TrackerOptions _options;
        private readonly IMeasurementStore _store;
        private readonly IHubContext<TrackersHub> _hub;
        private readonly System.Threading.SemaphoreSlim _pingSemaphore = new System.Threading.SemaphoreSlim(50); // limit concurrency

        public PingWorker(ILogger<PingWorker> logger, IOptions<TrackerOptions> options, IMeasurementStore store, IHubContext<TrackersHub> hub)
        {
            _logger = logger;
            _options = options.Value;
            _store = store;
            _hub = hub;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Ping worker starting; tracking {Count} IPs every {Interval}", _options.IpAddresses.Count, _options.PingInterval);

            while (!stoppingToken.IsCancellationRequested)
            {
                var tasks = new Task[_options.IpAddresses.Count];
                for (int i = 0; i < _options.IpAddresses.Count; i++)
                {
                    var ip = _options.IpAddresses[i];
                    tasks[i] = PingAndStoreAsync(ip, stoppingToken);
                }

                await Task.WhenAll(tasks);

                // After a round, push snapshots for all tracked IPs to connected clients
                await foreach (var tracker in _store.GetAllTrackersAsync(stoppingToken))
                {
                    var last = tracker.PingResults.Count > 0 ? tracker.PingResults.Values.Last() : null;
                    var validResponses = tracker.PingResults.Values.Where(r => r.IsReachable).ToList();
                    var avg = validResponses.Any() ? validResponses.Average(r => (double)r.ResponseTimeMs) : 0.0;
                    var availability = tracker.PingResults.Count > 0 ? (double)validResponses.Count / tracker.PingResults.Count : 0.0;

                    var samples = tracker.PingResults.Values.Select(r => new {
                        timestamp = r.Timestamp,
                        isReachable = r.IsReachable,
                        responseTimeMs = r.ResponseTimeMs
                    }).ToList();

                    var snapshot = new {
                        ip = new { displayName = tracker.IpAddress.DisplayName, address = tracker.IpAddress.Address },
                        lastResponseTimeMs = last?.ResponseTimeMs ?? -1,
                        avgResponseTimeMs = avg,
                        availability = availability,
                        samples
                    };

                    _logger.LogDebug("Pushing snapshot for {Ip}", tracker.IpAddress.Address);

                    try
                    {
                        await _hub.Clients.All.SendAsync("TrackerUpdated", snapshot, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to push tracker snapshot for {Ip}", tracker.IpAddress.Address);
                    }
                }

                _logger.LogDebug("Finished pushing snapshots for round");

                await Task.Delay(_options.PingInterval, stoppingToken);
            }

            _logger.LogInformation("Ping worker stopping");
        }

        private async Task PingAndStoreAsync(IpAddress ip, CancellationToken cancellationToken)
        {
            await _pingSemaphore.WaitAsync(cancellationToken);
            try
            {
                var timestamp = DateTime.UtcNow;
                using var ping = new Ping();
                var reply = await ping.SendPingAsync(ip.Address, 1000);
                var isReachable = reply.Status == IPStatus.Success;
                var responseTime = isReachable ? reply.RoundtripTime : -1;

                _logger.LogDebug("Ping {Ip} -> {Status} ({Time}ms)", ip.Address, reply.Status, responseTime);

                var result = new MeasurementResult(timestamp, isReachable, responseTime);

                _store.AddMeasurement(ip, result);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Ping failed for {Ip}", ip.Address);
                var result = new MeasurementResult(DateTime.UtcNow, false, -1);
                _store.AddMeasurement(ip, result);
            }
            finally
            {
                _pingSemaphore.Release();
            }
        }
    }
}
