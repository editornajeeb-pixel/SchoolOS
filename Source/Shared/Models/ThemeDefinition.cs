namespace SchoolOS.Shared.Models;

public sealed record ThemeDefinition(string Name, IReadOnlyDictionary<string, string> Tokens);
