using Microsoft.Extensions.DependencyInjection;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class ServiceCollectionAdapter(IServiceCollection services) : IServiceCollectionAdapter
{
    public void AddSingleton<TService, TImplementation>() where TService : class where TImplementation : class, TService => services.AddSingleton<TService, TImplementation>();
    public void AddScoped<TService, TImplementation>() where TService : class where TImplementation : class, TService => services.AddScoped<TService, TImplementation>();
}
