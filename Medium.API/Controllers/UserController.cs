using MediatR;
using Medium.Application.Features.User.Command;
using Medium.Application.Features.User.Query;
using Microsoft.AspNetCore.Mvc;

namespace Medium.API.Controllers;

[ApiController]
[Route("api/[controller]/[action]")]
public class UserController : ControllerBase
{
    private readonly IMediator _mediator;

    public UserController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromForm] CreateUserCommand command)
    {
        int result = await _mediator.Send(command);

        if (result == 1)
        {
            return Ok("Foydalanuvchi muvaffaqiyatli yaratildi!");
        }

        return BadRequest("Xatolik!");
    }


    [HttpPut]
    public async Task<IActionResult> Update([FromForm] UpdateUserCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result == 1)
        {
            return Ok("Foydalanuvchi muvaffaqiyatli tahrirlandi!");
        }

        return BadRequest("Xatolik!");
    }


    [HttpDelete]
    public async Task<IActionResult> Delete([FromForm] DeleteUserCommand command)
    {
        var result = await _mediator.Send(command);
        
        if (result == 1)
        {
            return Ok("Foydalanuvchi muvaffaqiyatli o'chirildi!");
        }

        return BadRequest("Xatolik!");
    }


    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var result = await _mediator.Send(new GetUserQuery());

        if (result == null)
        {
            return BadRequest("404. Hech qanday foydalanuvchi topilmadi!");
        }

        return Ok(result);
    }


    [HttpGet]
    public async Task<IActionResult> GetById([FromForm] GetUserByIdQuery command)
    {
        var result = await _mediator.Send(new GetUserByIdQuery(command.id));
        
        if (result == null)
        {
            return BadRequest("404. Hech qanday foydalanuvchi topilmadi!");
        }

        return Ok(result);
    }
    
    
    [HttpGet]
    public async Task<IActionResult> Search([FromQuery] SearchUserQuery command)
    {
        var result = await _mediator.Send(new SearchUserQuery(command.term));
        
        if (result == null)
        {
            return BadRequest("404. Hech qanday foydalanuvchi topilmadi!");
        }

        return Ok(result);
    }
    
    
    [HttpGet]
    public async Task<IActionResult> Top()
    {
        var result = await _mediator.Send(new GetTopUserQuery());

        if (result == null)
        {
            return BadRequest("404. Hech qanday foydalanuvchi topilmadi!");
        }

        return Ok(result);
    }
    
}