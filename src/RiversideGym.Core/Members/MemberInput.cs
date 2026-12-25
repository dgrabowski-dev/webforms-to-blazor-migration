namespace RiversideGym.Core.Members;

/// <summary>What a user submits when adding or editing a member.</summary>
public sealed record MemberInput(
    string FirstName,
    string LastName,
    string Email,
    string? Phone,
    MembershipType MembershipType,
    bool IsActive);
