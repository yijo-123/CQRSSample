using CoreCQRS_0.Features.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Features.Handlers.Categories.CommandHandlers
{
    public class CreateCategoryCommandHandler
    {
        readonly ICategoryRepository _categoryRepository;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task Handle(CreateCategoryCommand command)
        {
            Category c = new();
            c.CategoryName = command.CategoryName;
            c.Description = command.Description;
            c.CreatedDate = DateTime.Now;
            c.Status = Models.Enums.DataStatus.Inserted;

            await _categoryRepository.CreateAsync(c);
        }
    }
}
