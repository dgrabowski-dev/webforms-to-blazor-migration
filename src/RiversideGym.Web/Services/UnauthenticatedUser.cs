using RiversideGym.Core.Common;

namespace RiversideGym.Web.Services;

/// <summary>
/// Placeholder until authentication is migrated. Audit entries record this name,
/// so it is obvious in the data which changes were made before real identities were available.
/// </summary>
public sealed class UnauthenticatedUser : ICurrentUser
{
    public string Name => "unauthenticated";
}
