using CoreCQRS_0.Mediator.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Categories.CommandHandlers
{
    public class RemoveCategoryCommandHandler : IRequestHandler<RemoveCategoryCommand>
    {
        readonly ICategoryRepository _categoryRepository;
        public RemoveCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task Handle(RemoveCategoryCommand request, CancellationToken cancellationToken)
        {
           Category value = await _categoryRepository.GetByIdAsync(request.Id);
            await _categoryRepository.RemoveAsync(value);
        }
    }
}
