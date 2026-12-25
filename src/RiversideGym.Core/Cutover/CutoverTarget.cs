namespace RiversideGym.Core.Cutover;

/// <summary>Which app serves a module. Stored as text because the legacy app reads it with plain SQL.</summary>
public enum CutoverTarget
{
    Legacy,
    Modern,
}
