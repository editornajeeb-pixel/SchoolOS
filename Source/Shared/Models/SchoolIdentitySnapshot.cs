namespace SchoolOS.Shared.Models;

public sealed record SchoolIdentitySnapshot(
    string SchoolCode,
    string SchoolName,
    string AcademicYear,
    string? LogoRelativePath,
    long IdentityVersion)
{
    public static SchoolIdentitySnapshot Empty { get; } = new(string.Empty, string.Empty, string.Empty, null, 0);
}
