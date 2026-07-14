using LibraryLending.Domain.Entities;

namespace LibraryLending.Domain.Repositories
{
    public interface IBookRepository
    {
        Task<Book?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    }
}
