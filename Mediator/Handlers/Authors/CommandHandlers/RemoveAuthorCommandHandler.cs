using CoreCQRS_0.Mediator.Commands.Authors;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Authors.CommandHandlers
{
    public class RemoveAuthorCommandHandler : IRequestHandler<RemoveAuthorCommand>
    {
        readonly IAuthorRepository _authorRepository;
        public RemoveAuthorCommandHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        public async Task Handle(RemoveAuthorCommand request, CancellationToken cancellationToken)
        {
           Author value = await _authorRepository.GetByIdAsync(request.Id);
            await _authorRepository.RemoveAsync(value);
        }
    }
}
