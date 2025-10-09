using CoreCQRS_0.Mediator.Results.Categories;
using MediatR;

namespace CoreCQRS_0.Mediator.Queries.Categories
{
    public class GetCategoryByIdQuery : IRequest <GetCategoryByIdQueryResult>
    {
        public int Id { get; set; }
        public GetCategoryByIdQuery(int id)
        {
            Id = id;
        }
    }
}
