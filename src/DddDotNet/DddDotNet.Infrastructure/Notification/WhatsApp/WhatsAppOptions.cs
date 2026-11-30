using System;
using System.Text.RegularExpressions;

namespace DddDotNet.Infrastructure.Notification.WhatsApp;

public class WhatsAppOptions
{
    public string AccessToken { get; set; }

    public string PhoneNumberId { get; set; }

    public string ApiVersion { get; set; }

    internal void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(AccessToken);
        if (PhoneNumberId == null || !Regex.IsMatch(PhoneNumberId, @"\A[0-9]+\z"))
        {
            throw new ArgumentException("A numeric Meta phone number ID is required.", nameof(PhoneNumberId));
        }

        if (ApiVersion == null || !Regex.IsMatch(ApiVersion, @"\Av[0-9]+\.[0-9]+\z"))
        {
            throw new ArgumentException("Specify a supported Graph API version, including the v prefix.", nameof(ApiVersion));
        }
    }
}
