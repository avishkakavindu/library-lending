using LibraryLending.Domain.Entities;

namespace LibraryLending.Domain.Repositories
{
    public interface ILoanRepository
    {
        void Add(Loan loan);
    }
}
