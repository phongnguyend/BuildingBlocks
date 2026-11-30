using Microsoft.Extensions.DependencyInjection;
using System;

namespace DddDotNet.Infrastructure.Notification.WhatsApp;

public static class DependencyInjection
{
    public static IServiceCollection AddWhatsAppNotification(this IServiceCollection services, WhatsAppOptions options)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();

        services.AddHttpClient(nameof(WhatsAppNotification))
            .AddTypedClient<IWhatsAppNotification>((client, _) => new WhatsAppNotification(client, options));

        return services;
    }
}
