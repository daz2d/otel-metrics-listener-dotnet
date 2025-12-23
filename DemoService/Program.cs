using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using System.Diagnostics.Metrics;

// Create metrics meter
var meter = new Meter("demo-meter", "1.0.0");

// Create different metric types
var requestCounter = meter.CreateCounter<long>("http.server.requests", "requests", "Total number of HTTP requests");
var requestDuration = meter.CreateHistogram<double>("http.server.request.duration", "ms", "Duration of HTTP requests");
var activeConnections = meter.CreateUpDownCounter<long>("http.server.active_connections", "connections", "Number of active connections");

// Configure OpenTelemetry
using var meterProvider = Sdk.CreateMeterProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault()
        .AddService("demo-service", "1.0.0"))
    .AddMeter("demo-meter")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4318/v1/metrics");
        options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
    })
    .Build();

Console.WriteLine("\n🚀 Demo Metric Service Started (.NET)");
Console.WriteLine("📊 Emitting metrics to http://localhost:4318/v1/metrics");
Console.WriteLine("⏱️  Export interval: 3 seconds\n");

var random = new Random();
var methods = new[] { "GET", "POST", "PUT", "DELETE" };
var statuses = new[] { 200, 201, 400, 404, 500 };
var routes = new[] { "/api/users", "/api/products", "/api/orders", "/health" };

// Simulate HTTP requests
var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
while (await timer.WaitForNextTickAsync())
{
    var method = methods[random.Next(methods.Length)];
    var status = statuses[random.Next(statuses.Length)];
    var route = routes[random.Next(routes.Length)];
    var duration = random.NextDouble() * 500 + 50;
    
    var tags = new KeyValuePair<string, object?>[]
    {
        new("http.method", method),
        new("http.status_code", status),
        new("http.route", route)
    };
    
    requestCounter.Add(1, tags);
    requestDuration.Record(duration, tags);
    
    Console.WriteLine($"📤 {method} {route} - {status} ({duration:F2}ms)");
    
    // Simulate connection changes
    if (random.Next(2) == 0)
    {
        var change = random.Next(2) == 0 ? 1 : -1;
        activeConnections.Add(change);
        Console.WriteLine($"🔌 Active connections {(change > 0 ? "+" : "")}{change}");
    }
}
