using LibraryLending.Application.Dtos;
using LibraryLending.Domain.Repositories;
using MediatR;

namespace LibraryLending.Application.Queries.GetMemberLoans
{
    public sealed class GetMemberLoansQueryHandler: IRequestHandler<GetMemberLoansQuery, IReadOnlyList<LoanDto>>
    {
        private readonly ILoanRepository _loanRepository;

        public GetMemberLoansQueryHandler(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository;
        }

        public async Task<IReadOnlyList<LoanDto>> Handle(GetMemberLoansQuery request, CancellationToken cancellationToken)
        {
            var loans = await _loanRepository.GetByMemberIdAsync(request.MemberID, cancellationToken);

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
