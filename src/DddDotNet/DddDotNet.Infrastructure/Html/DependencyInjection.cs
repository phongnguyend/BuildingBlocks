using DddDotNet.CrossCuttingConcerns.Html;
using DddDotNet.Domain.Entities;
using DddDotNet.Infrastructure.HtmlGenerators;
using Microsoft.Extensions.DependencyInjection;
using RazorLight;
using System;

namespace DddDotNet.Infrastructure.Html;

public static class DependencyInjection
{
    public static IServiceCollection AddHtmlGenerator(this IServiceCollection services)
    {
        var engine = new RazorLightEngineBuilder()
               .UseFileSystemProject(Environment.CurrentDirectory)
               .UseMemoryCachingProvider()
               .Build();

        services.AddSingleton<IRazorLightEngine>(engine);
        services.AddSingleton<IHtmlWriter<ConfigurationEntry>, ConfigurationEntryHtmlWriter>();

        return services;
    }
}
