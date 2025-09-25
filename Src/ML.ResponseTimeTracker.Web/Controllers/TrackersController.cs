using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ML.ResponseTimeTracker.Web.Model;
using ML.ResponseTimeTracker.Web.Services;

namespace ML.ResponseTimeTracker.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrackersController : ControllerBase
{
    private readonly IMeasurementStore _store;

    public TrackersController(IMeasurementStore store)
    {
        _store = store;
    }

    [HttpGet]
    public async Task<IActionResult> Get(int page = 0, int pageSize = 100)
    {
        var items = new List<object>();
        var total = 0;

        await foreach (var tracker in _store.GetAllTrackersAsync(HttpContext.RequestAborted))
        {
            total++;
            if (items.Count >= (page + 1) * pageSize) continue;
            if (total <= page * pageSize) continue;

            var last = tracker.PingResults.Count > 0 ? tracker.PingResults.Values.Last() : null;
            var validResponses = tracker.PingResults.Values.Where(r => r.IsReachable).ToList();
            var avg = validResponses.Any() ? validResponses.Average(r => (double)r.ResponseTimeMs) : 0.0;
            var availability = tracker.PingResults.Count > 0 ? (double)validResponses.Count / tracker.PingResults.Count : 0.0;

            var samples = tracker.PingResults.Values.Select(r => new {
                timestamp = r.Timestamp,
                isReachable = r.IsReachable,
                responseTimeMs = r.ResponseTimeMs
            }).ToList();

            items.Add(new {
                ip = new { displayName = tracker.IpAddress.DisplayName, address = tracker.IpAddress.Address },
                lastResponseTimeMs = last?.ResponseTimeMs ?? -1,
                avgResponseTimeMs = avg,
                availability = availability,
                samples
            });
        }

        var result = new {
            page,
            pageSize,
            total,
            items
        };

        return Ok(result);
    }
}
