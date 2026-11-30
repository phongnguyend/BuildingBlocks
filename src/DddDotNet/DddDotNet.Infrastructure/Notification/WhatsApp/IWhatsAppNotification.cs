using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DddDotNet.Infrastructure.Notification.WhatsApp;

public interface IWhatsAppNotification
{
    Task<string> SendAsync(WhatsAppMessage message, CancellationToken cancellationToken = default);

    Task<string> SendTemplateAsync(WhatsAppTemplateMessage message, CancellationToken cancellationToken = default);
}

public class WhatsAppMessage
{
    public string PhoneNumber { get; set; }

    public string Message { get; set; }
}

public class WhatsAppTemplateMessage
{
    public string PhoneNumber { get; set; }

    public string TemplateName { get; set; }

    public string LanguageCode { get; set; }

    // Positional text parameters for the template body, in placeholder order.
    public IReadOnlyList<string> BodyParameters { get; set; } = new List<string>();
}
