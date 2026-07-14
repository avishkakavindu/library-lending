using LibraryLending.Domain.Entities;
using LibraryLending.Domain.Repositories;
using MediatR;


namespace LibraryLending.Application.Commands.CheckOutBook
{
    public sealed class CheckOutBookCommandHandler: IRequestHandler<CheckOutBookCommand, Guid>
    {
        private readonly IBookRepository _bookRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CheckOutBookCommandHandler(
            IBookRepository bookRepository,
            IMemberRepository memberRepository,
            ILoanRepository loanRepository,
            IUnitOfWork unitOfWork)
        {
            _bookRepository = bookRepository;
            _memberRepository = memberRepository;
            _loanRepository = loanRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(CheckOutBookCommand request, CancellationToken cancellationToken)
        {
            var book = await _bookRepository.GetByIdAsync(request.BookId, cancellationToken);
            if (book == null) { 
                throw new ArgumentException($"Book with ID {request.BookId} not found.");
            }

            var member = await _memberRepository.GetByIdAsync(request.MemberId, cancellationToken);
            if (member == null) { 
                throw new InvalidOperationException($"Member with ID {request.MemberId} not found.");
            }

            book.CheckOut();

            var loan = Loan.Create(book.Id, member.Id);
            _loanRepository.Add(loan);

            await _unitOfWork.SaveChangeAsync(cancellationToken);
            return loan.Id;
        }
    }
}
