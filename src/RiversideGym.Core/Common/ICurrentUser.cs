namespace RiversideGym.Core.Common;

/// <summary>Who is making a change, for the audit trail.</summary>
public interface ICurrentUser
{
    string Name { get; }
}
