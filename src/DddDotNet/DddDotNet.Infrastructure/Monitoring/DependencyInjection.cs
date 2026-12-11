using DddDotNet.Infrastructure.Monitoring.OpenTelemetry;
using Microsoft.Extensions.DependencyInjection;

namespace DddDotNet.Infrastructure.Monitoring;

public static class DependencyInjection
{
    public static IServiceCollection AddMonitoringServices(this IServiceCollection services, MonitoringOptions monitoringOptions = null)
    {
        if (monitoringOptions?.OpenTelemetry?.IsEnabled ?? false)
        {
            services.AddClassifiedAdsOpenTelemetry(monitoringOptions.OpenTelemetry);
        }

        return services;
    }
}
