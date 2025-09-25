using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace ML.ResponseTimeTracker.Web.Hubs;

public class TrackersHub : Hub
{
    // No server methods required right now; hub used to push tracker snapshots to clients
}
