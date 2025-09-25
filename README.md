# ML.ResponseTimeTracker

A small .NET web app that periodically pings configured IP addresses, stores recent response-time measurements and availability, and displays them in a web UI with live updates (SignalR) and per-host charts.

## Features

- Background pinger that records response time and availability for configured IPs.
- In-memory measurement store and paged UI listing tracked hosts.
- Live updates via SignalR and visualization with Chart.js.
- Configuration via `appsettings.json` and environment variables.

## How it looks

![alt text](Docs/screenshot.png)

## How to configure

The tracked IPs and timing are configured in the `Tracker` section of `appsettings.json` (located in `Src/ML.ResponseTimeTracker.Web/appsettings.json`):

Example:

```json
"Tracker": {
  "IpAddresses": [
    { "Address": "8.8.8.8", "DisplayName": "Google DNS" },
    { "Address": "1.1.1.1", "DisplayName": "Cloudflare DNS" }
  ],
  "PingInterval": "00:00:01",
  "TimeWindow": "00:10:00"
}
```

- `IpAddresses` — list of objects with `Address` and `DisplayName` to track.
- `PingInterval` — how often to ping each target (TimeSpan format).
- `TimeWindow` — how long to keep samples (affects chart range, TimeSpan format).

You can also override settings with environment variables. .NET configuration binds environment variables using `__` as a section separator. Examples:

- Set ping interval:

  - Windows PowerShell: `$env:Tracker__PingInterval = "00:00:02"`
  - Linux/macOS: `export Tracker__PingInterval="00:00:02"`

- Override a specific IP entry (by array index):

  - `$env:Tracker__IpAddresses__0__Address = "8.8.4.4"`
  - `$env:Tracker__IpAddresses__0__DisplayName = "Alternate DNS"`

For more complex overrides it's usually easiest to edit `appsettings.json` or provide a full overriding JSON file.

There is also a `Ui` section available for client-side settings (refresh interval, debug logging, chart thresholds). These are exposed to the UI via `/ui/options`.

## How to build and run

Requirements: .NET SDK (recommended: .NET 9). Verify with `dotnet --version`.

From the repository root:

- Restore and build:

  dotnet restore
  dotnet build

- Run the web project:

  dotnet run --project Src/ML.ResponseTimeTracker.Web

The app will start Kestrel. Open a browser at the URL shown in the terminal (e.g. `https://localhost:5001` or `http://localhost:5000`).

Reload the main page; the UI shows tracked IPs and live-updating charts. Adjust `appsettings.json` or environment variables and restart the app for configuration changes to take effect.

## Development notes

- Main UI page: `Src/ML.ResponseTimeTracker.Web/Pages/Index.cshtml`.
- Background pinger: `Services/PingWorker.cs`.
- Configuration classes in `Src/ML.ResponseTimeTracker.Web/Configuration`.
