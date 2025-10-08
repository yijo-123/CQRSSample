using CoreCQRS_0.Features.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Models.Enums;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Features.Handlers.Categories.CommandHandlers
{
    public class UpdateCategoryCommandHandler
    {
        readonly ICategoryRepository _categoryRepository;

        public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task Handle(UpdateCategoryCommand command)
        {
            Category category = await _categoryRepository.GetByIdAsync(command.Id);
            category.CategoryName = command.CategoryName;
            category.Description = command.Description;
            category.UpdatedDate = DateTime.Now;
            category.Status = DataStatus.Updated;

            await _categoryRepository.UpdateAsync(category);
        }
    }
}
