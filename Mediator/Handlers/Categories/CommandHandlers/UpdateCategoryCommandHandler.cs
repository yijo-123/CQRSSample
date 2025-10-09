using CoreCQRS_0.Mediator.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Categories.CommandHandlers
{
    public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand>
    {
        readonly ICategoryRepository _categoryRepository; 
        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
        {
            Category value = await _categoryRepository.GetByIdAsync(request.Id);
            value.CategoryName = request.CategoryName;
            value.Description = request.Description;
            value.UpdatedDate = DateTime.Now;
            value.Status = Models.Enums.DataStatus.Updated;
            await _categoryRepository.UpdateAsync(value);
        }
    }
}
