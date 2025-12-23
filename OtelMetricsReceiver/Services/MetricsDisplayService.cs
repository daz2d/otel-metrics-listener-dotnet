using OtelMetricsReceiver.Models;

namespace OtelMetricsReceiver.Services;

public class MetricsDisplayService
{
    public void DisplayMetrics(OtlpMetricsRequest request)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
        
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine($"[{timestamp}] ⚡ Metrics Received");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(new string('─', 80));
        Console.ResetColor();
        
        if (request.ResourceMetrics == null) return;
        
        foreach (var resourceMetric in request.ResourceMetrics)
        {
            DisplayResourceAttributes(resourceMetric.Resource);
            DisplayScopeMetrics(resourceMetric.ScopeMetrics);
        }
        
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(new string('─', 80));
        Console.ResetColor();
    }
    
    private void DisplayResourceAttributes(Resource? resource)
    {
        if (resource?.Attributes == null) return;
        
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("📦 Resource Attributes:");
        Console.ResetColor();
        
        foreach (var attr in resource.Attributes)
        {
            var value = GetAttributeValue(attr.Value);
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"   {attr.Key}: {value}");
            Console.ResetColor();
        }
    }
    
    private void DisplayScopeMetrics(List<ScopeMetric>? scopeMetrics)
    {
        if (scopeMetrics == null) return;
        
        foreach (var scopeMetric in scopeMetrics)
        {
            var scopeName = scopeMetric.Scope?.Name ?? "unknown";
            var scopeVersion = scopeMetric.Scope?.Version;
            
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"🔭 Scope: {scopeName}{(scopeVersion != null ? $" v{scopeVersion}" : "")}");
            Console.ResetColor();
            
            if (scopeMetric.Metrics != null)
            {
                foreach (var metric in scopeMetric.Metrics)
                {
                    DisplayMetric(metric);
                }
            }
        }
    }
    
    private void DisplayMetric(Metric metric)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"   📊 {metric.Name}");
        Console.ResetColor();
        
        if (!string.IsNullOrEmpty(metric.Description))
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"      Description: {metric.Description}");
            Console.ResetColor();
        }
        
        if (!string.IsNullOrEmpty(metric.Unit))
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"      Unit: {metric.Unit}");
            Console.ResetColor();
        }
        
        var metricData = metric.Gauge ?? metric.Sum ?? metric.Histogram;
        var dataType = metric.Gauge != null ? "gauge" : metric.Sum != null ? "sum" : "histogram";
        
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"      Type: {dataType}");
        Console.ResetColor();
        
        if (metricData?.DataPoints != null)
        {
            var pointNum = 1;
            foreach (var dataPoint in metricData.DataPoints)
            {
                DisplayDataPoint(dataPoint, pointNum++);
            }
        }
    }
    
    private void DisplayDataPoint(DataPoint dataPoint, int pointNum)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"      Point {pointNum}:");
        Console.ResetColor();
        
        if (dataPoint.AsInt.HasValue)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"         Value: {dataPoint.AsInt}");
            Console.ResetColor();
        }
        else if (dataPoint.AsDouble.HasValue)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"         Value: {dataPoint.AsDouble}");
            Console.ResetColor();
        }
        
        if (dataPoint.Attributes != null && dataPoint.Attributes.Any())
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("         Attributes:");
            foreach (var attr in dataPoint.Attributes)
            {
                var value = GetAttributeValue(attr.Value);
                Console.WriteLine($"            {attr.Key}: {value}");
            }
            Console.ResetColor();
        }
        
        if (dataPoint.TimeUnixNano != null && long.TryParse(dataPoint.TimeUnixNano, out var nanos))
        {
            var dateTime = DateTimeOffset.FromUnixTimeMilliseconds(nanos / 1000000).UtcDateTime;
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"         Time: {dateTime:yyyy-MM-ddTHH:mm:ss.fffZ}");
            Console.ResetColor();
        }
        
        if (dataPoint.Count.HasValue)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"         Count: {dataPoint.Count}");
            Console.ResetColor();
        }
        
        if (dataPoint.SumValue.HasValue)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine($"         Sum: {dataPoint.SumValue}");
            Console.ResetColor();
        }
    }
    
    private string GetAttributeValue(AnyValue? value)
    {
        if (value == null) return "null";
        if (value.StringValue != null) return value.StringValue;
        if (value.IntValue.HasValue) return value.IntValue.Value.ToString();
        if (value.DoubleValue.HasValue) return value.DoubleValue.Value.ToString();
        if (value.BoolValue.HasValue) return value.BoolValue.Value.ToString();
        return "unknown";
    }
}
