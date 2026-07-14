using LibraryLending.Domain.Entities;
using LibraryLending.Domain.Repositories;
using MediatR;

namespace LibraryLending.Application.Commands.ReturnBook
{
    public sealed class ReturnBookCommandHandler: IRequestHandler<ReturnBookCommand>
    {
        private readonly ILoanRepository _loanRepository;
        private readonly IBookRepository _bookRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ReturnBookCommandHandler(
            ILoanRepository loanRepository,
            IBookRepository bookRepository,
            IUnitOfWork unitOfWork)
        {
            _loanRepository = loanRepository;
            _bookRepository = bookRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(ReturnBookCommand request, CancellationToken cancellationToken)
        {
            var loan = await _loanRepository.GetByIdAsync(request.LoanId, cancellationToken);
            if (loan == null)
            {
                throw new ArgumentException($"Loan with ID {request.LoanId} not found.");
            }
            var book = await _bookRepository.GetByIdAsync(loan.BookId, cancellationToken);
            if (book == null)
            {
                throw new InvalidOperationException($"Book with ID {loan.BookId} not found.");
            }
            loan.MarkAsReturned();
            book.Return();
            await _unitOfWork.SaveChangeAsync(cancellationToken);
        }
    }
}
