using DddDotNet.CrossCuttingConcerns.DateTimes;
using Microsoft.Extensions.DependencyInjection;

namespace DddDotNet.Infrastructure.DateTimes;

public static class DependencyInjection
{
    public static IServiceCollection AddDateTimeProvider(this IServiceCollection services)
    {
        _ = services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        return services;
    }
}
