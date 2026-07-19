namespace SchoolOS.Shared.Services;

public interface INavigationService : IService
{
    IReadOnlyCollection<string> RegisteredRoutes { get; }
    void Register(string route);
    bool CanNavigate(string route);
}
