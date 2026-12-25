namespace RiversideGym.Core.Members;

/// <summary>
/// Stored as text in the legacy dbo.Members table ('Standard', 'Premium', 'Student'),
/// so the names must not change while the legacy app still reads the table.
/// </summary>
public enum MembershipType
{
    Standard,
    Premium,
    Student,
}
