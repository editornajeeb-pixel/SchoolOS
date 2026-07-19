using System.Text.Json;
using SchoolOS.Shared.Constants;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class ConfigurationManager(IStorageService storage) : IConfigurationManager
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public T Get<T>(string section) where T : class, new()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(section);
        var content = storage.ReadTextAsync(StorageAreas.Configuration, $"{section}.json").GetAwaiter().GetResult();
        return string.IsNullOrWhiteSpace(content) ? new T() : JsonSerializer.Deserialize<T>(content, JsonOptions) ?? new T();
    }

    public Task SaveAsync<T>(string section, T value, CancellationToken cancellationToken = default) where T : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(section);
        ArgumentNullException.ThrowIfNull(value);
        return storage.WriteTextAsync(StorageAreas.Configuration, $"{section}.json", JsonSerializer.Serialize(value, JsonOptions), cancellationToken);
    }
}
