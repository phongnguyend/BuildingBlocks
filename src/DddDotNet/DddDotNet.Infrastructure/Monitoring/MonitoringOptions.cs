using DddDotNet.Infrastructure.Monitoring.OpenTelemetry;

namespace DddDotNet.Infrastructure.Monitoring;

public class MonitoringOptions
{
    public OpenTelemetryOptions OpenTelemetry { get; set; }
}
