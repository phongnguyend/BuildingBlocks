using DddDotNet.Infrastructure.Notification.Email;
using DddDotNet.Infrastructure.Notification.Sms;
using DddDotNet.Infrastructure.Notification.WhatsApp;
using Microsoft.Extensions.DependencyInjection;

namespace DddDotNet.Infrastructure.Notification;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationServices(this IServiceCollection services, NotificationOptions options)
    {
        services.AddEmailNotification(options.Email);

        services.AddSmsNotification(options.Sms);

        if (options.WhatsApp != null)
        {
            services.AddWhatsAppNotification(options.WhatsApp);
        }

        return services;
    }
}
