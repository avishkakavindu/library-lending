namespace LibraryLending.Domain.Entities
{
    public class Loan
    {
        private const int LoanPeriodDays = 14; // Loan period of 14 days
        public Guid Id { get; }
        public Guid BookId { get; }
        public Guid MemberId { get; }
        public DateTime CheckedOutAtUtc { get; }
        public DateTime DueAtUtc { get; }
        public DateTime? ReturnedAtUtc { get; private set; }

        public bool IsReturned => ReturnedAtUtc.HasValue;

        private Loan(Guid id, Guid bookId, Guid memberId, DateTime checkedOutAtUtc, DateTime dueAtUtc)
        {
            Id = id;
            BookId = bookId;
            MemberId = memberId;
            CheckedOutAtUtc = checkedOutAtUtc;
            DueAtUtc = dueAtUtc;
        }

        public static Loan Create(Guid bookId, Guid memberId)
        {
            var checkedOutAtUtc = DateTime.UtcNow;
            var dueAtUtc = checkedOutAtUtc.AddDays(LoanPeriodDays);
            return new Loan(Guid.NewGuid(), bookId, memberId, checkedOutAtUtc, dueAtUtc);
        }

        public void MarkAsReturned() { 
            if (IsReturned)
            {
                throw new InvalidOperationException("The book has already been returned.");
            }
            ReturnedAtUtc = DateTime.UtcNow;
        }
    }
}
