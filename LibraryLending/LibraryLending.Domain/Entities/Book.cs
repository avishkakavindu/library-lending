using LibraryLending.Domain.Events;
using LibraryLending.Domain.ValueObjects;

namespace LibraryLending.Domain.Entities
{
    public class Book
    {
        private readonly List<BookCheckedOutEvent> _domainEvents = new();

        public Guid Id { get; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public Isbn Isbn { get; private set; }
        public bool IsCheckedOut { get; private set; }

        public IReadOnlyCollection<BookCheckedOutEvent> DomainEvents => _domainEvents.AsReadOnly();

        public Book(Guid id, string title, string author, Isbn isbn)
        {
            Id = id;
            Title = title;
            Author = author;
            Isbn = isbn;
            IsCheckedOut = false;
        }

        public void CheckOut()
        {
            if (IsCheckedOut)
            {
                throw new InvalidOperationException("Book is already checked out.");
            }
            IsCheckedOut = true;
            _domainEvents.Add(new BookCheckedOutEvent(Id, DateTime.UtcNow));
        }

        public void Return()
        {
            if (!IsCheckedOut)
            {
                throw new InvalidOperationException("Book is not checked out.");
            }
            IsCheckedOut = false;
        }

        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}
