using MediatR;

namespace CoreCQRS_0.Mediator.Commands.Categories
{
    public class RemoveCategoryCommand : IRequest
    {
        public int Id { get; set; }
        public RemoveCategoryCommand(int id)
        {
            Id = id;
        }
    }
}
