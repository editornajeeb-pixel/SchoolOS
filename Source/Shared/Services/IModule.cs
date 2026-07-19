namespace SchoolOS.Shared.Services;

public interface IModule
{
    string Id { get; }
    void Initialize();
    void RegisterServices(IServiceCollectionAdapter services);
    void RegisterNavigation(INavigationService navigation);
    void RegisterPermissions();
    void RegisterReports();
    void RegisterPrintTemplates();
    void RegisterLocalization();
    void RegisterSettings();
}

public interface IServiceCollectionAdapter
{
    void AddSingleton<TService, TImplementation>() where TService : class where TImplementation : class, TService;
    void AddScoped<TService, TImplementation>() where TService : class where TImplementation : class, TService;
}

public interface IModuleRegistry : IService
{
    IReadOnlyCollection<IModule> Modules { get; }
    void Register(IModule module);
}
