using LibraryLending.Domain.Entities;
using LibraryLending.Domain.Repositories;
using MediatR;

namespace LibraryLending.Application.Commands.RegisterMember
{
    public sealed class RegisterMemberCommandHandler: IRequestHandler<RegisterMemberCommand, Guid>
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IUnitOfWork _unitOfWork;
        
        public RegisterMemberCommandHandler(IMemberRepository memberRepository, IUnitOfWork unitOfWork)
        {
            _memberRepository = memberRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> Handle(RegisterMemberCommand request, CancellationToken cancellationToken)
        {
            var member = new Member(Guid.NewGuid(), request.Name, request.Email);
            _memberRepository.Add(member);
            await _unitOfWork.SaveChangeAsync(cancellationToken);
            return member.Id;
        }>
    }
}
