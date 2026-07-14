using LibraryLending.Domain.Entities;

namespace LibraryLending.Domain.Repositories
{
    public interface ILoanRepository
    {
        void Add(Loan loan);

        Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
