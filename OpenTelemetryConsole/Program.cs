using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using OpenTelemetry.Metrics;


var serviceName = "my-console-app";
var serviceVersion = "1.0.0";

// Configure TracerProvider
var tracerProvider = Sdk.CreateTracerProviderBuilder()
    .AddSource(serviceName)
    .ConfigureResource(resource => resource
        .AddService(serviceName, serviceVersion))
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:17011/v1/traces");
        options.Protocol = OtlpExportProtocol.HttpProtobuf;
    })
    .Build();

// Configure MeterProvider
var meterProvider = Sdk.CreateMeterProviderBuilder()
    .AddMeter(serviceName)
    .ConfigureResource(resource => resource
        .AddService(serviceName, serviceVersion))
    .AddOtlpExporter(options =>
    {
        options.Endpoint = new Uri("http://localhost:17011/v1/metrics");
        options.Protocol = OtlpExportProtocol.HttpProtobuf;
    })
    .Build();

// Your application code here

// Cleanup
tracerProvider?.Dispose();
meterProvider?.Dispose();
