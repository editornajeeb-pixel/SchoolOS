using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class StorageService(ApplicationPaths paths) : IStorageService
{
    public string GetPath(string area, params string[] relativeSegments)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(area);
        var areaPath = Path.GetFullPath(Path.Combine(paths.Root, area));
        var areaRoot = areaPath.EndsWith(Path.DirectorySeparatorChar) ? areaPath : areaPath + Path.DirectorySeparatorChar;
        var candidate = Path.GetFullPath(Path.Combine([areaPath, .. relativeSegments]));
        if (!candidate.StartsWith(areaRoot, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("Storage path escapes its managed area.");
        }

        return candidate;
    }

    public async Task<string?> ReadTextAsync(string area, string fileName, CancellationToken cancellationToken = default)
    {
        var path = GetPath(area, fileName);
        return File.Exists(path) ? await File.ReadAllTextAsync(path, cancellationToken) : null;
    }

    public async Task WriteTextAsync(string area, string fileName, string content, CancellationToken cancellationToken = default)
    {
        var path = GetPath(area, fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        await File.WriteAllTextAsync(path, content, cancellationToken);
    }

    public void AppendText(string area, string fileName, string content)
    {
        var path = GetPath(area, fileName);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.AppendAllText(path, content);
    }

    public bool Exists(string area, string fileName) => File.Exists(GetPath(area, fileName));
}
