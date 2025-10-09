using MediatR;

namespace CoreCQRS_0.Mediator.Commands.Authors
{
    public class CreateAuthorCommand : IRequest
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
      
    }
}
