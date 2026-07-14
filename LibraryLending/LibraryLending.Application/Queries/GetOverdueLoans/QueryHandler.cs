
using LibraryLending.Application.Dtos;
using LibraryLending.Domain.Repositories;
using MediatR;

namespace LibraryLending.Application.Queries.GetOverdueLoans
{
    public sealed class GetOverdueLoansQueryHandler : IRequestHandler<GetOverdueLoansQuery, IReadOnlyList<LoanDto>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetOverdueLoansQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<IReadOnlyList<LoanDto>> Handle(GetOverdueLoansQuery request, CancellationToken cancellationToken)
        {
            var loans = await _loanRepository.GetOverdueAsync(DateTime.UtcNow, cancellationToken);

            return loans
                .Select(loan => new LoanDto(
                    loan.Id,
                    loan.BookId,
                    loan.MemberId,
                    loan.CheckedOutAtUtc,
                    loan.DueAtUtc,
                    loan.ReturnedAtUtc,
                    loan.IsReturned))
                .ToList();
        }
    }
}
