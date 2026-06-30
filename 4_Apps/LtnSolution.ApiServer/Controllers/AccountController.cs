using LtnSolution.Application.Features.Account.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace LtnSolution.ApiServer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
    public AccountController(IMediator mediator) => _mediator = mediator;

    [HttpPost("login")]
    public async Task<ActionResult<string>> Login(LoginCommand command)
    {
        var token = await _mediator.Send(command);
        return Ok(new { Token = token });
    }
    }
}
