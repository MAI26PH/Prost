using Microsoft.Extensions.Options;

namespace Prost.Api.Common.Options;

internal static partial class OptionsDependencyInjectionExtensions
{
    private static OptionsBuilder<TOptions> AddOptions<TOptions>(
        this IServiceCollection services,
        OptionsAttribute attribute)
        where TOptions : class => services
            .AddOptions<TOptions>()
            .BindConfiguration(attribute.Name)
            .ValidateDataAnnotations()
            .ValidateOnStart();
}
