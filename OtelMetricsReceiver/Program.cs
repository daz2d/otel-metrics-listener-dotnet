using OtelMetricsReceiver.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddSingleton<MetricsDisplayService>();

// Configure Kestrel to listen on port 4318
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenAnyIP(4318);
});

var app = builder.Build();

app.UseAuthorization();
app.MapControllers();

// Display startup message
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("\n🎯 OpenTelemetry Metrics Receiver Started (.NET)");
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Cyan;
Console.WriteLine($"📡 Listening on: http://localhost:4318");
Console.WriteLine("📝 Logging: Console output");
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine(new string('━', 80));
Console.ResetColor();
Console.ForegroundColor = ConsoleColor.Gray;
Console.WriteLine("Waiting for metrics...\n");
Console.ResetColor();

app.Run();
