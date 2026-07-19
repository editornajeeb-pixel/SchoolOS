namespace SchoolOS.Shared.Models;

public abstract class Entity
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    public string Status { get; set; } = EntityStatuses.Active;
    public long Version { get; set; }
    public DateTimeOffset CreatedDate { get; init; } = DateTimeOffset.UtcNow;
    public string? CreatedBy { get; init; }
    public DateTimeOffset? UpdatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedDate { get; set; }
    public string? DeletedBy { get; set; }
}

public static class EntityStatuses
{
    public const string Active = "Active";
    public const string Inactive = "Inactive";
    public const string Archived = "Archived";
}
