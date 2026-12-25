namespace RiversideGym.Core.Cutover;

/// <summary>One row of app.ModuleCutover: the switch both apps read to decide who serves a module.</summary>
public sealed class ModuleCutover
{
    public required string ModuleKey { get; init; }

    public CutoverTarget Target { get; set; }

    public DateTimeOffset ChangedAtUtc { get; set; }

    public string ChangedBy { get; set; } = "";
}
