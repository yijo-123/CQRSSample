using CoreCQRS_0.Mediator.Commands.Authors;
using CoreCQRS_0.Mediator.Queries.Authors;
using CoreCQRS_0.Mediator.Results.Authors;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CoreCQRS_0.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorController : ControllerBase
    {
        readonly IMediator _mediator;
        public AuthorController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> AuthorList()
        {
            List<GetAuthorQueryResult> authors = await _mediator.Send(new GetAuthorQuery());
            return Ok(authors);    
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAuthor(int id)
        {
            return Ok(await _mediator.Send(new GetAuthorByIdQuery(id)));    
        }
        [HttpPost]
        public async Task<IActionResult> CreateAuthor(CreateAuthorCommand command)
        {
           await _mediator.Send(command);
            return Ok("Ekleme Basarılıdır");
        }
        [HttpPut]   
        public async Task<IActionResult> UpdateAuthor(UpdateAuthorCommand command)
        {
            await _mediator.Send(command);
            return Ok("Guncelleme Basarılıdır");
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAuthor(int id)
        {
            await _mediator.Send(new RemoveAuthorCommand(id));
            return Ok("Silme Basarılıdır");
        }

    }
}
