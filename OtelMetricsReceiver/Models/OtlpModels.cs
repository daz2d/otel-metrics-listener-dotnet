using Newtonsoft.Json;

namespace OtelMetricsReceiver.Models;

public class OtlpMetricsRequest
{
    [JsonProperty("resourceMetrics")]
    public List<ResourceMetric>? ResourceMetrics { get; set; }
}

public class ResourceMetric
{
    [JsonProperty("resource")]
    public Resource? Resource { get; set; }
    
    [JsonProperty("scopeMetrics")]
    public List<ScopeMetric>? ScopeMetrics { get; set; }
}

public class Resource
{
    [JsonProperty("attributes")]
    public List<KeyValue>? Attributes { get; set; }
}

public class ScopeMetric
{
    [JsonProperty("scope")]
    public InstrumentationScope? Scope { get; set; }
    
    [JsonProperty("metrics")]
    public List<Metric>? Metrics { get; set; }
}

public class InstrumentationScope
{
    [JsonProperty("name")]
    public string? Name { get; set; }
    
    [JsonProperty("version")]
    public string? Version { get; set; }
}

public class Metric
{
    [JsonProperty("name")]
    public string? Name { get; set; }
    
    [JsonProperty("description")]
    public string? Description { get; set; }
    
    [JsonProperty("unit")]
    public string? Unit { get; set; }
    
    [JsonProperty("gauge")]
    public MetricData? Gauge { get; set; }
    
    [JsonProperty("sum")]
    public MetricData? Sum { get; set; }
    
    [JsonProperty("histogram")]
    public MetricData? Histogram { get; set; }
}

public class MetricData
{
    [JsonProperty("dataPoints")]
    public List<DataPoint>? DataPoints { get; set; }
}

public class DataPoint
{
    [JsonProperty("attributes")]
    public List<KeyValue>? Attributes { get; set; }
    
    [JsonProperty("asInt")]
    public long? AsInt { get; set; }
    
    [JsonProperty("asDouble")]
    public double? AsDouble { get; set; }
    
    [JsonProperty("timeUnixNano")]
    public string? TimeUnixNano { get; set; }
    
    [JsonProperty("count")]
    public long? Count { get; set; }
    
    [JsonProperty("sum")]
    public double? SumValue { get; set; }
    
    [JsonProperty("bucketCounts")]
    public List<long>? BucketCounts { get; set; }
    
    [JsonProperty("explicitBounds")]
    public List<double>? ExplicitBounds { get; set; }
}

public class KeyValue
{
    [JsonProperty("key")]
    public string? Key { get; set; }
    
    [JsonProperty("value")]
    public AnyValue? Value { get; set; }
}

public class AnyValue
{
    [JsonProperty("stringValue")]
    public string? StringValue { get; set; }
    
    [JsonProperty("intValue")]
    public long? IntValue { get; set; }
    
    [JsonProperty("doubleValue")]
    public double? DoubleValue { get; set; }
    
    [JsonProperty("boolValue")]
    public bool? BoolValue { get; set; }
}
