namespace RiversideGym.Core.Members;

public interface IMemberStore
{
    /// <summary>Searches first name, last name and email. Ordered by last name, first name, id, as the legacy search was.</summary>
    Task<IReadOnlyList<Member>> SearchAsync(string? term, CancellationToken cancellationToken);

    Task<Member?> FindAsync(int memberId, CancellationToken cancellationToken);

    Task<bool> EmailInUseAsync(string email, int? exceptMemberId, CancellationToken cancellationToken);

    Task<Member> AddAsync(Member member, CancellationToken cancellationToken);

    Task UpdateAsync(Member member, CancellationToken cancellationToken);
}
