using CoreCQRS_0.Mediator.Queries.Authors;
using CoreCQRS_0.Mediator.Results.Authors;
using CoreCQRS_0.Models.Entitites;
using CoreCQRS_0.Repositories.Abstarct;
using MediatR;

namespace CoreCQRS_0.Mediator.Handlers.Authors.QueryHandlers
{
    public class GetAuthorByIdQueryHandler : IRequestHandler<GetAuthorByIdQuery, GetAuthorByIdQueryResult>
    {
        readonly IAuthorRepository _authorRepository;
        public GetAuthorByIdQueryHandler(IAuthorRepository authorRepository)
        {
           _authorRepository = authorRepository;
        }
        public async Task<GetAuthorByIdQueryResult> Handle(GetAuthorByIdQuery request, CancellationToken cancellationToken)
        {
           Author value = await _authorRepository.GetByIdAsync(request.Id);
            return new GetAuthorByIdQueryResult
            {
                Id = value.Id,
                FirstName = value.FirstName,
                LastName = value.LastName
            };
        }
    }
}
