using SchoolOS.Shared.Models;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class ThemeService : IThemeService
{
    public ThemeDefinition Current { get; private set; } = new("System", new Dictionary<string, string>());
    public event EventHandler<ThemeDefinition>? ThemeChanged;

    public void Apply(ThemeDefinition theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        Current = theme;
        ThemeChanged?.Invoke(this, theme);
    }
}
