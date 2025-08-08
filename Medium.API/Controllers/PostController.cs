using MediatR;
using Medium.Application.DTOs;
using Medium.Application.Features.Post.Command;
using Medium.Application.Features.Post.Query;
using Medium.Application.Features.User.Command;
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


    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdatePostCommand command)
    {
        var result = await _mediator.Send(command);

        if (result == 0)
        {
            return BadRequest("Xatolik");
        }

        return Ok("Tahrirlandi!");
    }


    [HttpDelete]
    public async Task<IActionResult> Delete([FromForm] DeletePostCommand command)
    {
        var result = await _mediator.Send(command);

        if (result == 0)
        {
            return BadRequest("Xatolik!");
        }

        return Ok("O'chirildi!");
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

    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] GetPostByIdQuery command)
    {
        var result = await _mediator.Send(new GetPostByIdQuery(command.id));

        if (result == null)
        {
            return BadRequest("Hali hech qanday maqola mavjud emas");
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchPostQuery command)
    {
        var result = await _mediator.Send(new SearchPostQuery(command.term));
        
        if (result == null)
        {
            return BadRequest("Hali hech qanday maqola mavjud emas");
        }

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> Latest()
    {
        var result = await _mediator.Send(new GetLastQuery());
        
        if (result == null)
        {
            return BadRequest("Hali hech qanday maqola mavjud emas");
        }

        return Ok(result);
    }


    [HttpGet]
    public async Task<IActionResult> Filter([FromQuery] FilterPostQuery command)
    {
        if (!DateTime.TryParse(command.start, out _) || !DateTime.TryParse(command.finish, out _))
        {
            return BadRequest("Noto'g'ri sana formati. Iltimos, 'YYYY-MM-DD' formatida kiriting.");
        }

        var result = await _mediator.Send(new FilterPostQuery(command.start, command.finish));
    
        if (result == null || !result.Any())
        {
            return NotFound("Berilgan oralikda maqolalar topilmadi");
        }

        return Ok(result);
    }
}