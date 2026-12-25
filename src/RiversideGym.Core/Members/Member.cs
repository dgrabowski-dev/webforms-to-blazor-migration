namespace RiversideGym.Core.Members;

/// <summary>A gym member. Maps onto the legacy dbo.Members table, which the modern app reads but does not own.</summary>
public sealed class Member
{
    public int MemberId { get; set; }

    public string FirstName { get; set; } = "";

    public string LastName { get; set; } = "";

    public string Email { get; set; } = "";

    public string? Phone { get; set; }

    public MembershipType MembershipType { get; set; } = MembershipType.Standard;

    /// <summary>Legacy column type is DATETIME in server local time, so this is not converted to UTC.</summary>
    public DateTime JoinedOn { get; set; }

    public bool IsActive { get; set; } = true;

    public string FullName => $"{FirstName} {LastName}";
}
