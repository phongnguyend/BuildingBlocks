using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace DddDotNet.Infrastructure.Notification.WhatsApp;

public class WhatsAppNotification : IWhatsAppNotification
{
    private readonly HttpClient _client;
    private readonly string _accessToken;
    private readonly Uri _messagesUri;

    public WhatsAppNotification(HttpClient client, WhatsAppOptions options)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(options);
        options.Validate();
        _client = client;
        _accessToken = options.AccessToken;
        _messagesUri = new Uri($"https://graph.facebook.com/{options.ApiVersion}/{options.PhoneNumberId}/messages");
    }

    public Task<string> SendAsync(WhatsAppMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ValidatePhoneNumber(message.PhoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.Message);

        return SendPayloadAsync(new
        {
            messaging_product = "whatsapp",
            to = message.PhoneNumber,
            type = "text",
            text = new { body = message.Message }
        }, cancellationToken);
    }

    public Task<string> SendTemplateAsync(WhatsAppTemplateMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);
        ValidatePhoneNumber(message.PhoneNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.TemplateName);
        ArgumentException.ThrowIfNullOrWhiteSpace(message.LanguageCode);

        var template = new Dictionary<string, object>
        {
            ["name"] = message.TemplateName,
            ["language"] = new { code = message.LanguageCode }
        };

        if (message.BodyParameters?.Count > 0)
        {
            foreach (var parameter in message.BodyParameters)
            {
                ArgumentException.ThrowIfNullOrWhiteSpace(parameter);
            }

            template["components"] = new[]
            {
                new
                {
                    type = "body",
                    parameters = message.BodyParameters.Select(value => new { type = "text", text = value }).ToArray()
                }
            };
        }

        return SendPayloadAsync(new
        {
            messaging_product = "whatsapp",
            to = message.PhoneNumber,
            type = "template",
            template
        }, cancellationToken);
    }

    private static void ValidatePhoneNumber(string phoneNumber)
    {
        if (phoneNumber == null || !Regex.IsMatch(phoneNumber, @"\A[1-9][0-9]{1,14}\z"))
        {
            throw new ArgumentException("Use an international phone number with country code and digits only.", nameof(phoneNumber));
        }
    }

    private async Task<string> SendPayloadAsync(object payload, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, _messagesUri);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
        request.Content = JsonContent.Create(payload);

        using var response = await _client.SendAsync(request, cancellationToken);

        // Do not include response bodies in exceptions: they can contain recipient data.
        response.EnsureSuccessStatusCode();

        using var result = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken);
        if (result != null &&
            result.RootElement.TryGetProperty("messages", out var messages) &&
            messages.ValueKind == JsonValueKind.Array && messages.GetArrayLength() > 0 &&
            messages[0].TryGetProperty("id", out var id) && id.ValueKind == JsonValueKind.String &&
            !string.IsNullOrWhiteSpace(id.GetString()))
        {
            return id.GetString();
        }

        throw new InvalidOperationException("WhatsApp returned a successful response without a message ID.");
    }
}
