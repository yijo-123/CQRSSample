using CoreCQRS_0.Mediator.Commands.Authors;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Authors.CommandHandlers
{
    public class UpdateAuthorCommandHandler : IRequestHandler<UpdateAuthorCommand>
    {
        readonly IAuthorRepository _authorRepository;
        public UpdateAuthorCommandHandler(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }
        public async Task Handle(UpdateAuthorCommand request, CancellationToken cancellationToken)
        {
            Author value = await _authorRepository.GetByIdAsync(request.Id);
            value.FirstName = request.FirstName;
            value.LastName = request.LastName;
            value.UpdatedDate = DateTime.Now;
            value.Status = Models.Enums.DataStatus.Updated;
            await _authorRepository.UpdateAsync(value);
        }
    }
}
