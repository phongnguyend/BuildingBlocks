# WhatsApp Cloud API notifications

Configure `AccessToken`, `PhoneNumberId` (the Meta ID, not the phone number), and `ApiVersion` (a supported version including `v`) in the `Notification:WhatsApp` configuration section. Store the access token in user secrets or a production secret store.

```csharp
using DddDotNet.Infrastructure.Notification.WhatsApp;
using Microsoft.Extensions.DependencyInjection;

var options = configuration.GetSection("Notification:WhatsApp").Get<WhatsAppOptions>();
services.AddWhatsAppNotification(options);
```

Alternatively, the existing `AddNotificationServices` registration includes WhatsApp when `NotificationOptions.WhatsApp` is configured. Inject `IWhatsAppNotification` into your service:

```csharp
var messageId = await notification.SendTemplateAsync(new WhatsAppTemplateMessage
{
    PhoneNumber = "84912345678",
    TemplateName = "hello_world",
    LanguageCode = "en_US"
}, cancellationToken);

var replyId = await notification.SendAsync(new WhatsAppMessage
{
    PhoneNumber = "84912345678",
    Message = "Your import is complete."
}, cancellationToken);
```

Use the test sender and a verified test recipient from Meta API Setup for `hello_world`. Production templates must exist in your account with the specified language. `BodyParameters` supports positional text placeholders in template bodies; header, button, media, and named parameters are not implemented.

Free-form text requires an open customer service window. Follow Meta's opt-in and template rules for business-initiated messaging. The returned message ID indicates API acceptance, not delivery; delivery tracking and inbound messages require a separate webhook implementation.

HTTP failures throw `HttpRequestException` with the status code. Response bodies are not included in exceptions. Cancellation is propagated. No automatic retries are configured, since retrying an ambiguous send can duplicate messages.

- [Meta setup guide](https://developers.facebook.com/documentation/business-messaging/whatsapp/get-started)
- [WhatsApp messaging policy](https://whatsappbusiness.com/policy/)
