using CoreCQRS_0.Features.Commands.Categories;
using CoreCQRS_0.Features.Handlers.Categories.CommandHandlers;
using CoreCQRS_0.Features.Handlers.Categories.QueryHandlers;
using CoreCQRS_0.Features.Queries.Categories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreCQRS_0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        readonly GetCategoryQueryHandler _getCategoryQueryHandler;
        readonly GetCategoryByIdQueryHandler _getCategoryByIdQueryHandler;
        readonly CreateCategoryCommandHandler _createCategoryCommandHandler;
        readonly UpdateCategoryCommandHandler _updateCategoryCommandHandler;
        readonly RemoveCategoryCommandHandler _removeCategoryCommandHandler;

        public CategoryController(GetCategoryQueryHandler getCategoryQueryHandler, GetCategoryByIdQueryHandler getCategoryByIdQueryHandler, CreateCategoryCommandHandler createCategoryCommandHandler, UpdateCategoryCommandHandler updateCategoryCommandHandler, RemoveCategoryCommandHandler removeCategoryCommandHandler)
        {
            _getCategoryQueryHandler = getCategoryQueryHandler;
            _getCategoryByIdQueryHandler = getCategoryByIdQueryHandler;
            _createCategoryCommandHandler = createCategoryCommandHandler;
            _updateCategoryCommandHandler = updateCategoryCommandHandler;
            _removeCategoryCommandHandler = removeCategoryCommandHandler;
        }
        [HttpGet]
        public async Task<IActionResult> CategoryList()
        {

            return Ok(await _getCategoryQueryHandler.Handle());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            return Ok(await _getCategoryByIdQueryHandler.Handle(new GetCategoryByIdQuery(id)));
        }
        //[HttpPost]
        //public async Task<IActionResult> CreateCategory(CreateCategoryCommand command)
        //{
        //    await _createCategoryCommandHandler.Handle(command);
        //    return Ok("Veri ekleme basarılıdır");
        //}
        //[HttpPut]
        //public async Task<IActionResult> UpdateCategory(UpdateCategoryCommand command)
        //{
        //    await _updateCategoryCommandHandler.Handle(command);
        //    return Ok("Veri guncelleme basarılıdır");
        //}
        //[HttpDelete]
        //public async Task<IActionResult> RemoveCategory(int id)
        //{
        //    await _removeCategoryCommandHandler.Handle(new RemoveCategoryCommand(id));
        //    return Ok("Veri silme basarılıdır");
    }
}

