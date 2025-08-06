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
}