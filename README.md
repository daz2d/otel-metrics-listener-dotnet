# OpenTelemetry Metrics Listener (.NET/C#)

A real-time OpenTelemetry metrics listener built with ASP.NET Core that displays OTEL metrics as they arrive.

> **C# version** of the Node.js [otel-metrics-listener](https://github.com/daz2d/otel-metrics-listener)

## Features

✅ Real-time metric display with color-coded console output  
✅ ASP.NET Core Web API receiver  
✅ Support for OTLP HTTP Protocol  
✅ Handles gauge, sum, histogram metrics  
✅ .NET 9+ compatible  
✅ Cross-platform (Windows, Linux, macOS)  

## Quick Start

### Prerequisites
- [.NET SDK 9.0+](https://dotnet.net/download)

### Installation

```bash
git clone <this-repo>
cd otel-metrics-listener-dotnet
```

### Run the Receiver

```bash
cd OtelMetricsReceiver
dotnet run
```

You'll see:
```
🎯 OpenTelemetry Metrics Receiver Started (.NET)
📡 Listening on: http://localhost:4318
📝 Logging: Console output
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━
Waiting for metrics...
```

### Run the Demo Service

In another terminal:

```bash
cd DemoService
dotnet run
```

Watch metrics appear in the receiver in real-time! 🎉

## Project Structure

```
otel-metrics-listener-dotnet/
├── OtelMetricsReceiver/       # Main receiver application
│   ├── Controllers/            # API controllers
│   ├── Models/                 # OTLP data models
│   ├── Services/               # Display service
│   └── Program.cs              # Application entry point
├── DemoService/                # Demo metric emitter
│   └── Program.cs              # Demo application
└── README.md
```

## Usage

### Configure Your .NET Application

Install the OpenTelemetry packages:

```bash
dotnet add package OpenTelemetry
dotnet add package OpenTelemetry.Exporter.OpenTelemetryProtocol
dotnet add package OpenTelemetry.Extensions.Hosting
```

Configure the exporter:

```csharp
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;

var meterProvider = Sdk.CreateMeterProviderBuilder()
    .SetResourceBuilder(ResourceBuilder.CreateDefault()
        .AddService("your-service", "1.0.0"))
    .AddMeter("your-meter")
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:4318/v1/metrics");
        options.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
    })
    .Build();
```

### Environment Variables

```bash
export OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4318
export OTEL_EXPORTER_OTLP_PROTOCOL=http/protobuf
```

## API Endpoints

- `POST /v1/metrics` - Receive OTLP metrics
- `GET /v1/health` - Health check

## Building for Production

### Publish the Receiver

```bash
cd OtelMetricsReceiver
dotnet publish -c Release -o ./publish
```

### Run the Published App

```bash
cd publish
./OtelMetricsReceiver
```

## Development

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run
```

### Watch Mode (Auto-rebuild)

```bash
dotnet watch run
```

## Requirements

- .NET SDK 9.0 or later
- Compatible with: Windows, Linux, macOS

## Comparison with Node.js Version

| Feature | Node.js | .NET |
|---------|---------|------|
| Runtime | Node.js 14+ | .NET 9+ |
| Framework | Express | ASP.NET Core |
| Filtering | ✅ Yes | ⏳ Coming soon |
| File Logging | ✅ Yes | ⏳ Coming soon |
| Performance | Good | Excellent |
| Memory Usage | Low | Very Low |

## Troubleshooting

**Port already in use?**

Edit `OtelMetricsReceiver/Program.cs` and change the port:
```csharp
options.ListenAnyIP(8080); // Change from 4318
```

**Metrics not showing?**

1. Ensure your service is sending to `http://localhost:4318/v1/metrics`
2. Check the protocol is `http/protobuf`
3. Try the demo service first to verify setup

## Contributing

Contributions welcome! This is a companion project to the Node.js version.

## License

MIT License

## Related Projects

- [Node.js Version](https://github.com/daz2d/otel-metrics-listener) - Original JavaScript implementation
- [OpenTelemetry .NET](https://github.com/open-telemetry/opentelemetry-dotnet)

---

**Built with ❤️ for the .NET community**
