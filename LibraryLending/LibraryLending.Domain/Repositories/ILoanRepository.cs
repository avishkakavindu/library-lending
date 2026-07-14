using LibraryLending.Domain.Entities;

namespace LibraryLending.Domain.Repositories
{
    public interface ILoanRepository
    {
        void Add(Loan loan);

        Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task<IReadOnlyList<Loan>> GetByMemberIdAsync(Guid memberId, CancellationToken cancellationToken);
        Task<IReadOnlyList<Loan>> GetOverdueAsync(DateTime asOfUtc, CancellationToken cancellationToken);
    }
}
