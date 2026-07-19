using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class ModuleRegistry : IModuleRegistry
{
    private readonly Dictionary<string, IModule> modules = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<IModule> Modules => modules.Values;

    public void Register(IModule module)
    {
        ArgumentNullException.ThrowIfNull(module);
        if (!modules.TryAdd(module.Id, module)) throw new InvalidOperationException("Module identifiers must be unique.");
    }
}
