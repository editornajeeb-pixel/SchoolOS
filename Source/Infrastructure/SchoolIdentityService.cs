using System.Text.Json;
using SchoolOS.Shared.Constants;
using SchoolOS.Shared.Models;
using SchoolOS.Shared.Services;

namespace SchoolOS.Infrastructure;

public sealed class SchoolIdentityService(IStorageService storage) : ISchoolIdentityService
{
    private const string IdentityFileName = "identity.json";

    public SchoolIdentitySnapshot Current { get; private set; } = SchoolIdentitySnapshot.Empty;
    public event EventHandler<SchoolIdentitySnapshot>? IdentityChanged;

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        var content = await storage.ReadTextAsync(StorageAreas.SchoolIdentity, IdentityFileName, cancellationToken);
        if (string.IsNullOrWhiteSpace(content)) return;

        Current = JsonSerializer.Deserialize<SchoolIdentitySnapshot>(content) ?? SchoolIdentitySnapshot.Empty;
        IdentityChanged?.Invoke(this, Current);
    }
}
