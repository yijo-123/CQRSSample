using CoreCQRS_0.Features.Queries.Categories;
using CoreCQRS_0.Features.Results.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Features.Handlers.Categories.QueryHandlers
{
    public class GetCategoryByIdQueryHandler
    {
        ICategoryRepository _categoryrepository;

        public GetCategoryByIdQueryHandler(ICategoryRepository categoryrepository)
        {
            _categoryrepository = categoryrepository;
        }
        public async Task<GetCategoryByIdQueryResult> Handle(GetCategoryByIdQuery query)
        {
            Category value = await _categoryrepository.GetByIdAsync(query.Id);

            return new GetCategoryByIdQueryResult
            {
                CategoryName = value.CategoryName,
                Id = value.Id,
                Description = value.Description,
            };
        }
    }
}
