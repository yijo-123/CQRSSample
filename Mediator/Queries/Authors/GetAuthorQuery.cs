using CoreCQRS_0.Mediator.Results.Authors;
using MediatR;

namespace CoreCQRS_0.Mediator.Queries.Authors
{
    public class GetAuthorQuery : IRequest<List<GetAuthorQueryResult>>
    {

    }
}
