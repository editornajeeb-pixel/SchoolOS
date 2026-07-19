using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddSchoolOsInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton(new ApplicationPaths("SchoolOS"));
        services.AddSingleton<IStorageService, StorageService>();
        services.AddSingleton<IConfigurationManager, ConfigurationManager>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.AddSingleton<ISchoolIdentityService, SchoolIdentityService>();
        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IModuleRegistry, ModuleRegistry>();
        services.AddSingleton<IExceptionHandler, GlobalExceptionHandler>();
        services.AddSingleton<ILoggerProvider, RollingFileLoggerProvider>();
        services.AddLogging(static logging => logging.SetMinimumLevel(LogLevel.Information));
        return services;
    }
}
