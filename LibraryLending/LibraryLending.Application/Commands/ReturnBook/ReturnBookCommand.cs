using MediatR;

namespace LibraryLending.Application.Commands.ReturnBook
{
    public sealed record ReturnBookCommand(Guid LoanId) : IRequest;
}
