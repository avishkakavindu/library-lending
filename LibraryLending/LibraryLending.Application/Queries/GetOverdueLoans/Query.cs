using LibraryLending.Application.Dtos;
using MediatR;

namespace LibraryLending.Application.Queries.GetOverdueLoans
{
    public sealed record GetOverdueLoansQuery : IRequest<IReadOnlyList<LoanDto>>;
}
