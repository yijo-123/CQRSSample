using MediatR;

namespace CoreCQRS_0.Mediator.Commands.Authors
{
    public class RemoveAuthorCommand : IRequest
    {
        public int Id { get; set; }
        public RemoveAuthorCommand(int id)
        {
            Id = id;
        }
    }
}
