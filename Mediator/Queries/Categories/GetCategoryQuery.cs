using CoreCQRS_0.Mediator.Results.Categories;
using MediatR;

namespace CoreCQRS_0.Mediator.Queries.Categories
{
    public class GetCategoryQuery : IRequest <List<GetCategoryQueryResult>>
    {
    }
}
