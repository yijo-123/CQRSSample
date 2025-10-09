using CoreCQRS_0.Mediator.Commands.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Categories.CommandHandlers
{
    public class CreateCategoryCommandHandler : IRequestHandler<CreateCategoryCommand>
    {
        readonly ICategoryRepository _categoryRepository;
        public CreateCategoryCommandHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
        {
           Category category = new()
            {
                CategoryName = request.CategoryName,
                Description = request.Description,
                CreatedDate = DateTime.Now,
                Status = Models.Enums.DataStatus.Inserted
           };
            await _categoryRepository.CreateAsync(category);
        }
    }
}
