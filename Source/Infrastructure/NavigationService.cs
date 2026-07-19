using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class NavigationService : INavigationService
{
    private readonly HashSet<string> routes = new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> RegisteredRoutes => routes;

    public void Register(string route)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(route);
        if (!routes.Add(route)) throw new InvalidOperationException("Navigation routes must be unique.");
    }

    public bool CanNavigate(string route) => routes.Contains(route);
}
