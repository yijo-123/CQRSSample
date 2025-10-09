using CoreCQRS_0.Mediator.Results.Authors;
using MediatR;

namespace CoreCQRS_0.Mediator.Queries.Authors
{
    public class GetAuthorByIdQuery : IRequest<GetAuthorByIdQueryResult>
    {
        public int Id { get; set; }
        public GetAuthorByIdQuery( int id)
        {
            Id = id;
        }
    }
}
