namespace SchoolOS.Infrastructure;

public sealed class ApplicationPaths
{
    public ApplicationPaths(string applicationName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(applicationName);
        Root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), applicationName);
    }

    public string Root { get; }
}
