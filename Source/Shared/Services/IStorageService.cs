namespace SchoolOS.Shared.Services;

public interface IStorageService : IService
{
    string GetPath(string area, params string[] relativeSegments);
    Task<string?> ReadTextAsync(string area, string fileName, CancellationToken cancellationToken = default);
    Task WriteTextAsync(string area, string fileName, string content, CancellationToken cancellationToken = default);
    void AppendText(string area, string fileName, string content);
    bool Exists(string area, string fileName);
}
