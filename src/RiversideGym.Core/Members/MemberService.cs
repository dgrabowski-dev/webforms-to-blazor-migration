using System.Net.Mail;
using RiversideGym.Core.Auditing;
using RiversideGym.Core.Common;

namespace RiversideGym.Core.Members;

/// <summary>
/// Business rules for members. In the legacy app these lived in page code-behind and validator controls;
/// here they are in one place and covered by unit tests.
/// </summary>
public sealed class MemberService(IMemberStore store, IAuditLog auditLog, ICurrentUser currentUser, TimeProvider clock)
{
    public const string AuditEntityType = "Member";

    public Task<IReadOnlyList<Member>> SearchAsync(string? term, CancellationToken cancellationToken) =>
        store.SearchAsync(string.IsNullOrWhiteSpace(term) ? null : term.Trim(), cancellationToken);

    public Task<Member?> FindAsync(int memberId, CancellationToken cancellationToken) =>
        store.FindAsync(memberId, cancellationToken);

    public async Task<Result<Member>> AddAsync(MemberInput input, CancellationToken cancellationToken)
    {
        var normalised = Normalise(input);
        var errors = await ValidateAsync(normalised, memberId: null, cancellationToken);
        if (errors.Length > 0)
        {
            return Result.Failure<Member>(errors);
        }

        var member = new Member { JoinedOn = clock.GetLocalNow().DateTime };
        Apply(normalised, member);
        member = await store.AddAsync(member, cancellationToken);

        await RecordAsync(member.MemberId, "Created", $"Created {member.FullName} ({member.Email})", cancellationToken);
        return Result.Success(member);
    }

    public async Task<Result<Member>> UpdateAsync(int memberId, MemberInput input, CancellationToken cancellationToken)
    {
        var member = await store.FindAsync(memberId, cancellationToken);
        if (member is null)
        {
            return Result.Failure<Member>($"Member {memberId} no longer exists.");
        }

        var normalised = Normalise(input);
        var errors = await ValidateAsync(normalised, memberId, cancellationToken);
        if (errors.Length > 0)
        {
            return Result.Failure<Member>(errors);
        }

        var changes = DescribeChanges(member, normalised);
        if (changes.Count == 0)
        {
            return Result.Success(member);
        }

        Apply(normalised, member);
        await store.UpdateAsync(member, cancellationToken);
        await RecordAsync(memberId, "Updated", string.Join("; ", changes), cancellationToken);
        return Result.Success(member);
    }

    private static MemberInput Normalise(MemberInput input) => input with
    {
        FirstName = input.FirstName.Trim(),
        LastName = input.LastName.Trim(),
        Email = input.Email.Trim().ToLowerInvariant(),
        Phone = string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim(),
    };

    private async Task<string[]> ValidateAsync(MemberInput input, int? memberId, CancellationToken cancellationToken)
    {
        var errors = new List<string>();

        if (input.FirstName.Length is 0 or > 50)
        {
            errors.Add("First name is required and must be 50 characters or fewer.");
        }

        if (input.LastName.Length is 0 or > 50)
        {
            errors.Add("Last name is required and must be 50 characters or fewer.");
        }

        if (input.Email.Length > 256 || !MailAddress.TryCreate(input.Email, out _))
        {
            errors.Add("Enter a valid email address.");
        }
        // New rule: the legacy app allowed duplicate emails.
        else if (await store.EmailInUseAsync(input.Email, memberId, cancellationToken))
        {
            errors.Add("Another member already uses this email address.");
        }

        if (input.Phone is { Length: > 30 })
        {
            errors.Add("Phone must be 30 characters or fewer.");
        }

        if (!Enum.IsDefined(input.MembershipType))
        {
            errors.Add("Choose a membership type.");
        }

        return [.. errors];
    }

    private static void Apply(MemberInput input, Member member)
    {
        member.FirstName = input.FirstName;
        member.LastName = input.LastName;
        member.Email = input.Email;
        member.Phone = input.Phone;
        member.MembershipType = input.MembershipType;
        member.IsActive = input.IsActive;
    }

    private static List<string> DescribeChanges(Member before, MemberInput after)
    {
        var changes = new List<string>();
        Compare(nameof(Member.FirstName), before.FirstName, after.FirstName);
        Compare(nameof(Member.LastName), before.LastName, after.LastName);
        Compare(nameof(Member.Email), before.Email, after.Email);
        Compare(nameof(Member.Phone), before.Phone, after.Phone);
        Compare(nameof(Member.MembershipType), before.MembershipType.ToString(), after.MembershipType.ToString());
        Compare(nameof(Member.IsActive), before.IsActive.ToString(), after.IsActive.ToString());
        return changes;

        void Compare(string field, string? oldValue, string? newValue)
        {
            if (!string.Equals(oldValue, newValue, StringComparison.Ordinal))
            {
                changes.Add($"{field}: '{oldValue}' -> '{newValue}'");
            }
        }
    }

    private Task RecordAsync(int memberId, string action, string changes, CancellationToken cancellationToken) =>
        auditLog.RecordAsync(
            new AuditEntry
            {
                EntityType = AuditEntityType,
                EntityId = memberId.ToString(System.Globalization.CultureInfo.InvariantCulture),
                Action = action,
                Changes = changes,
                ChangedBy = currentUser.Name,
                ChangedAtUtc = clock.GetUtcNow(),
            },
            cancellationToken);
}
