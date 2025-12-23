# Quick Start Guide (.NET)

Get your OpenTelemetry Metrics Listener running in 5 minutes!

## Prerequisites

- [.NET SDK 9.0+](https://dotnet.microsoft.com/download)

## Installation

```bash
git clone <repository-url>
cd otel-metrics-listener-dotnet
```

## Run the Receiver

```bash
cd OtelMetricsReceiver
dotnet run
```

You should see:
```
🎯 OpenTelemetry Metrics Receiver Started (.NET)
📡 Listening on: http://localhost:4318
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Waiting for metrics...
```

## Test with Demo Service

Open a new terminal:

```bash
cd DemoService
dotnet run
```

Watch metrics flow into the receiver in real-time! 🎉

## Integrate with Your Application

### 1. Install NuGet Packages

```bash
dotnet add package OpenTelemetry
dotnet add package OpenTelemetry.Exporter.OpenTelemetryProtocol
```

### 2. Configure Your App

```csharp
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var meter Provider = Sdk.CreateMeterProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault()
        .AddService("your-service-name"))
    .AddMeter("your-meter-name")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4318/v1/metrics");
        options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
    })
    .Build();
```

### 3. Create Metrics

```csharp
var meter = new Meter("your-meter-name");
var counter = meter.CreateCounter<long>("requests");
counter.Add(1);
```

## Next Steps

- Read the full [README.md](README.md) for detailed documentation
- Check out both projects in your IDE
- Customize the receiver for your needs

## Troubleshooting

**No metrics appearing?**
- Verify endpoint is `http://localhost:4318/v1/metrics`
- Check protocol is `HttpProtobuf`
- Run the demo service to test

**Port 4318 in use?**
- Edit `OtelMetricsReceiver/Program.cs`
- Change `options.ListenAnyIP(4318)` to another port

That's it! You're ready to monitor metrics! 🚀
