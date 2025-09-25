using System;
using System.Linq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Microsoft.Extensions.Options;
using ML.ResponseTimeTracker.Web.Configuration;
using ML.ResponseTimeTracker.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog via the Host integration so there is no direct LoggerConfiguration construction here
builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddSignalR();

// Register measurement store as singleton
builder.Services.AddSingleton<IMeasurementStore, MeasurementStore>();

// Bind Tracker options and validate on start using a registered IValidateOptions<TrackerOptions> implementation
builder.Services.AddOptions<TrackerOptions>()
    .Bind(builder.Configuration.GetSection("Tracker"))
    .ValidateOnStart();

// Register the custom options validator
builder.Services.AddSingleton<IValidateOptions<TrackerOptions>, TrackerOptionsValidator>();

// Bind UI options and validate on start
builder.Services.AddOptions<UiOptions>()
    .Bind(builder.Configuration.GetSection("Ui"))
    .ValidateOnStart();

// Register UI options validator
builder.Services.AddSingleton<IValidateOptions<UiOptions>, UiOptionsValidator>();

// Register ping worker
builder.Services.AddHostedService<PingWorker>();

var app = builder.Build();

// Resolve an ILogger<Program> to use for startup logging
var logger = app.Services.GetRequiredService<ILogger<Program>>();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapRazorPages();
app.MapControllers();
app.MapHub<ML.ResponseTimeTracker.Web.Hubs.TrackersHub>("/hubs/trackers");

try
{
    logger.LogInformation("Starting web host");
    app.Run();
}
catch (Exception ex)
{
    // Log through the Microsoft logging abstraction - Serilog is the configured provider
    logger.LogCritical(ex, "Host terminated unexpectedly");
    throw;
}
