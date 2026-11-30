using DddDotNet.Infrastructure.Notification.WhatsApp;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace DddDotNet.IntegrationTests.Notification.WhatsApp;

public class WhatsAppNotificationTests
{
    [Fact]
    public async Task SendAsync_PostsTextAndReturnsMessageId()
    {
        var options = Options();
        var message = Message();

        using var handler = new StubHandler(async (request, token) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal($"https://graph.facebook.com/{options.ApiVersion}/{options.PhoneNumberId}/messages", request.RequestUri.ToString());
            Assert.Equal("Bearer", request.Headers.Authorization.Scheme);
            Assert.Equal(options.AccessToken, request.Headers.Authorization.Parameter);
            using var json = JsonDocument.Parse(await request.Content.ReadAsStringAsync(token));
            Assert.Equal("whatsapp", json.RootElement.GetProperty("messaging_product").GetString());
            Assert.Equal(message.PhoneNumber, json.RootElement.GetProperty("to").GetString());
            Assert.Equal("text", json.RootElement.GetProperty("type").GetString());
            Assert.Equal(message.Message, json.RootElement.GetProperty("text").GetProperty("body").GetString());
            return Success();
        });
        using var client = new HttpClient(handler);
        var sender = new WhatsAppNotification(client, options);
        Assert.Equal("wamid.test", await sender.SendAsync(message));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SendTemplateAsync_SerializesOptionalBodyParameters(bool withParameters)
    {
        using var handler = new StubHandler(async (request, token) =>
        {
            using var json = JsonDocument.Parse(await request.Content.ReadAsStringAsync(token));
            Assert.Equal("template", json.RootElement.GetProperty("type").GetString());
            var template = json.RootElement.GetProperty("template");
            Assert.Equal("hello_world", template.GetProperty("name").GetString());
            Assert.Equal("en_US", template.GetProperty("language").GetProperty("code").GetString());
            Assert.Equal(withParameters, template.TryGetProperty("components", out var components));
            if (withParameters)
            {
                Assert.Equal("body", components[0].GetProperty("type").GetString());
                Assert.Equal("text", components[0].GetProperty("parameters")[0].GetProperty("type").GetString());
                Assert.Equal("Alice", components[0].GetProperty("parameters")[0].GetProperty("text").GetString());
            }
            return Success();
        });
        using var client = new HttpClient(handler);
        var sender = new WhatsAppNotification(client, Options());
        Assert.Equal("wamid.test", await sender.SendTemplateAsync(new WhatsAppTemplateMessage
        {
            PhoneNumber = "84912345678",
            TemplateName = "hello_world",
            LanguageCode = "en_US",
            BodyParameters = withParameters ? new[] { "Alice" } : Array.Empty<string>()
        }));
    }

    [Fact]
    public async Task SendAsync_PropagatesApiFailureWithoutResponseBody()
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            Content = new StringContent("sensitive response")
        }));
        using var client = new HttpClient(handler);
        var sender = new WhatsAppNotification(client, Options());
        var error = await Assert.ThrowsAsync<HttpRequestException>(() => sender.SendAsync(Message()));
        Assert.Equal(HttpStatusCode.BadRequest, error.StatusCode);
        Assert.DoesNotContain("sensitive response", error.Message);
    }

    [Fact]
    public async Task SendAsync_RejectsMissingMessageId()
    {
        using var handler = new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}")
        }));
        using var client = new HttpClient(handler);
        var sender = new WhatsAppNotification(client, Options());
        await Assert.ThrowsAsync<InvalidOperationException>(() => sender.SendAsync(Message()));
    }

    [Fact]
    public async Task SendAsync_HonorsCancellation()
    {
        using var handler = new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.Infinite, token);
            return Success();
        });
        using var client = new HttpClient(handler);
        using var cancellation = new CancellationTokenSource();
        var sender = new WhatsAppNotification(client, Options());
        var sending = sender.SendAsync(Message(), cancellation.Token);
        cancellation.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => sending);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("+84912345678")]
    [InlineData("not-a-number")]
    public async Task SendAsync_RejectsInvalidRecipientBeforeHttp(string phoneNumber)
    {
        using var handler = new StubHandler((_, _) => throw new InvalidOperationException("HTTP must not be called"));
        using var client = new HttpClient(handler);
        var sender = new WhatsAppNotification(client, Options());
        var message = Message();
        message.PhoneNumber = phoneNumber;
        await Assert.ThrowsAsync<ArgumentException>(() => sender.SendAsync(message));
    }

    [Fact]
    public void Registration_ResolvesSenderAndRejectsInvalidConfiguration()
    {
        var services = new ServiceCollection();
        services.AddWhatsAppNotification(Options());
        using var provider = services.BuildServiceProvider();
        Assert.IsType<WhatsAppNotification>(provider.GetRequiredService<IWhatsAppNotification>());
        var invalid = Options();
        invalid.ApiVersion = "../invalid";
        Assert.Throws<ArgumentException>(() => new ServiceCollection().AddWhatsAppNotification(invalid));
    }

    private static WhatsAppOptions Options()
    {
        var options = new WhatsAppOptions();
        Configuration().GetSection("Notification:WhatsApp").Bind(options);
        return options;
    }

    private static WhatsAppMessage Message() => new WhatsAppMessage
    {
        PhoneNumber = Configuration()["Notification:WhatsApp:TestPhoneNumber"],
        Message = "Hello"
    };

    private static IConfiguration Configuration() => new ConfigurationBuilder()
        .AddJsonFile("appsettings.json")
        .AddUserSecrets("09f024f8-e8d1-4b78-9ddd-da941692e8fa")
        .Build();

    private static HttpResponseMessage Success() => new HttpResponseMessage(HttpStatusCode.OK)
    {
        Content = new StringContent("""{"messages":[{"id":"wamid.test"}]}""")
    };

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => send(request, cancellationToken);
    }
}
