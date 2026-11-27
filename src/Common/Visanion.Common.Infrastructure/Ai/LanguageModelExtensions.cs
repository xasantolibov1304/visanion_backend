namespace Visanion.Common.Infrastructure.Ai;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Application.Ai;

public static class LanguageModelExtensions
{
    public static IServiceCollection AddLanguageModel(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(AiOptions.SectionName);
        var options = section.Get<AiOptions>() ?? new AiOptions();

        services.Configure<AiOptions>(section);

        switch (AiProviderSelector.Select(options))
        {
            case AiProvider.Anthropic:
                services.AddHttpClient<ILanguageModel, AnthropicLanguageModel>(client =>
                    Configure(client, options.Anthropic, options.TimeoutSeconds));
                break;
            case AiProvider.Gemini:
                services.AddHttpClient<ILanguageModel, GeminiLanguageModel>(client =>
                    Configure(client, options.Gemini, options.TimeoutSeconds));
                break;
            default:
                services.AddSingleton<ILanguageModel, UnavailableLanguageModel>();
                break;
        }

        return services;
    }

    private static void Configure(HttpClient client, AiProviderOptions provider, int timeoutSeconds)
    {
        client.BaseAddress = new Uri(provider.BaseUrl);
        client.Timeout = TimeSpan.FromSeconds(timeoutSeconds);
    }
}
