using System.ComponentModel.DataAnnotations;
using RiversideGym.Core.Members;

namespace RiversideGym.Web.Services;

/// <summary>
/// Form model for the member page. Data annotations give instant feedback in the browser;
/// <see cref="MemberService"/> still enforces every rule, including ones that need the database.
/// </summary>
public sealed class MemberForm
{
    [Required, StringLength(50)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required, StringLength(50)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [StringLength(30)]
    public string? Phone { get; set; }

    public MembershipType MembershipType { get; set; } = MembershipType.Standard;

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public static MemberForm From(Member member) => new()
    {
        FirstName = member.FirstName,
        LastName = member.LastName,
        Email = member.Email,
        Phone = member.Phone,
        MembershipType = member.MembershipType,
        IsActive = member.IsActive,
    };

    public MemberInput ToInput() => new(FirstName, LastName, Email, Phone, MembershipType, IsActive);
}
