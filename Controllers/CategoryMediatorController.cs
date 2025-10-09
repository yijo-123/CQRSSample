
using CoreCQRS_0.Mediator.Commands.Categories;
using CoreCQRS_0.Mediator.Queries.Categories;
using CoreCQRS_0.Mediator.Results.Categories;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreCQRS_0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryMediatorController : ControllerBase
    {
        readonly IMediator _mediator;
        public CategoryMediatorController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult>CategoryList()
        {
            List<GetCategoryQueryResult> categories = await _mediator.Send(new GetCategoryQuery());
            return Ok(categories);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            return Ok(await _mediator.Send(new GetCategoryByIdQuery(id)));
        }


        [HttpPost("CreateCategory")]
        public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
        {
            await _mediator.Send(command);
            return Ok("Ekleme Basarılıdır");
        }
        [HttpPut("UpdateCategory")]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryCommand command)
        {
            await _mediator.Send(command);
            return Ok("Guncelleme Basarılıdır");
        }
        [HttpDelete("DeleteCategory")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            await _mediator.Send(new RemoveCategoryCommand(id));
            return Ok("Silme Basarılıdır");
        }
    }
}
