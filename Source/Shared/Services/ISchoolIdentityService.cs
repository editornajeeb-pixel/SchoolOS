using SchoolOS.Shared.Models;

namespace SchoolOS.Shared.Services;

public interface ISchoolIdentityService : IService
{
    SchoolIdentitySnapshot Current { get; }
    event EventHandler<SchoolIdentitySnapshot>? IdentityChanged;
    Task InitializeAsync(CancellationToken cancellationToken = default);
}
