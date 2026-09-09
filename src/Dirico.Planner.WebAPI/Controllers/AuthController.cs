using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Users.Commands.Login;
using Dirico.Planner.Application.Users.Commands.Logout;
using Dirico.Planner.Application.Users.Commands.Refresh;
using Dirico.Planner.Application.Users.DTOs;
using Microsoft.AspNetCore.Authorization;
using Dirico.Planner.WebAPI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Dirico.Planner.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator mediator;

    public AuthController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto request)
    {
        var result = await mediator.Send(new LoginCommand(request.Username, request.Password));
        return result.ToActionResult(this);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponseDto>> Refresh(RefreshTokenRequestDto request)
    {
        var result = await mediator.Send(new RefreshTokenCommand(request.RefreshToken));
        return result.ToActionResult(this);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequestDto request)
    {
        var result = await mediator.Send(new LogoutCommand(request.RefreshToken));
        return result.ToActionResult(this);
    }
}
