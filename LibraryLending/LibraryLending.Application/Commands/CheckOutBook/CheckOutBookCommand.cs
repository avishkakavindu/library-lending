using MediatR;

namespace LibraryLending.Application.Commands.CheckOutBook
{
    public sealed record CheckOutBookCommand(Guid BookId, Guid MemberId) : IRequest<Guid>;
}
