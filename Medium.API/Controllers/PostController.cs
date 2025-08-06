using MediatR;
using Medium.Application.Features.Post.Command;
using Medium.Application.Features.Post.Query;
using Microsoft.AspNetCore.Mvc;

namespace Medium.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class PostController : ControllerBase
{
    private readonly IMediator _mediator;

    public PostController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] AddPostCommand command)
    {
        int result = await _mediator.Send(command);

        if (result == 1)
        {
            return Ok("Maqola yaratildi!");
        }

        return BadRequest("Xatolik!");
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetPostQuery());

        if (result == null)
        {
            return BadRequest("Hali hech qanday maqola mavjud emas");
        }

        return Ok(result);
    }
}