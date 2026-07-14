using LibraryLending.Application.Dtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryLending.Application.Queries.GetMemberLoans
{
    public sealed record GetMemberLoansQuery(Guid MemberID): IRequest<IReadOnlyList<LoanDto>>;
}
