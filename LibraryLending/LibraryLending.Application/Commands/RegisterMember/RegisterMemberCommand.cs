using MediatR;

namespace LibraryLending.Application.Commands.RegisterMember
{
    public sealed record RegisterMemberCommand(string Name, string Email) : IRequest<Guid>;
}
