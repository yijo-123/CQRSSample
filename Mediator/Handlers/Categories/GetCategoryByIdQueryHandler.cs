using CoreCQRS_0.Mediator.Queries.Categories;
using CoreCQRS_0.Mediator.Results.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Categories
{
    public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, GetCategoryByIdQueryResult>
    {
        readonly ICategoryRepository _categoryRepository;
        public GetCategoryByIdQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
           Category value = await _categoryRepository.GetByIdAsync(request.Id);
            return new GetCategoryByIdQueryResult
            {
                Id = value.Id,
                CategoryName = value.CategoryName,
                Description = value.Description
            };
        }
    }
}
