using SchoolOS.Shared.Models;

namespace SchoolOS.Shared.Services;

public interface IThemeService : IService
{
    ThemeDefinition Current { get; }
    event EventHandler<ThemeDefinition>? ThemeChanged;
    void Apply(ThemeDefinition theme);
}
