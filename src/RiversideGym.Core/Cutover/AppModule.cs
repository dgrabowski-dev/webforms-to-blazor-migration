namespace RiversideGym.Core.Cutover;

/// <summary>The modules the system is split into for migration, one row each in app.ModuleCutover.</summary>
public static class AppModule
{
    public const string Members = "members";
    public const string Classes = "classes";

    /// <summary>Modules the modern app has implemented. Only these may be switched to <see cref="CutoverTarget.Modern"/>.</summary>
    public static readonly IReadOnlySet<string> ImplementedInModernApp = new HashSet<string>(StringComparer.Ordinal) { Members };

    public static readonly IReadOnlyList<string> All = [Members, Classes];
}
