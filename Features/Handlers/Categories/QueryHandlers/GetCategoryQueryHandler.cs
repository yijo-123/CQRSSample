using CoreCQRS_0.Features.Results.Categories;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;

namespace CoreCQRS_0.Features.Handlers.Categories.QueryHandlers
{
    public class GetCategoryQueryHandler
    {
        readonly ICategoryRepository _categoryrepository;

        public GetCategoryQueryHandler(ICategoryRepository categoryRepository)
        {
            _categoryrepository = categoryRepository;
        }

        public async Task<List<GetCategoryQueryResult>> Handle()
        {
            List<Category> values  = await _categoryrepository.GetAllAsync();
            return values.Select(x => new GetCategoryQueryResult
            {
                CategoryName = x.CategoryName,
                Description = x.Description,
                Id = x.Id
            }).ToList();
        }

    }
}
