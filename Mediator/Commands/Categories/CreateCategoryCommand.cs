using MediatR;

namespace CoreCQRS_0.Mediator.Commands.Categories
{
    public class CreateCategoryCommand : IRequest
    {
        public string CategoryName { get; set; }
        public string Description { get; set; }
    }
}
