using LibraryLending.Domain.Entities;

namespace LibraryLending.Domain.Repositories
{
    public interface IMemberRepository
    {
        Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        void Add(Member member);
    }
}
