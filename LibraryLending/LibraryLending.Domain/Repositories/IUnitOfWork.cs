namespace LibraryLending.Domain.Repositories
{
    public interface IUnitOfWork
    {
        Task SaveChangeAsync(CancellationToken cancellationToken);
    }
}
