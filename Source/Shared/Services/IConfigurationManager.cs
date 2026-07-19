namespace SchoolOS.Shared.Services;

public interface IConfigurationManager : IService
{
    T Get<T>(string section) where T : class, new();
    Task SaveAsync<T>(string section, T value, CancellationToken cancellationToken = default) where T : class;
}
