using CoreCQRS_0.Features.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Features.Handlers.Categories.CommandHandlers
{
    public class RemoveCategoryCommandHandler
    {
        readonly ICategoryRepository _categoryRepository;
        public RemoveCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public async Task Handle(RemoveCategoryCommand command)
        {
            Category value = await _categoryRepository.GetByIdAsync(command.Id);
            await _categoryRepository.RemoveAsync(value);
        }
    }
}
