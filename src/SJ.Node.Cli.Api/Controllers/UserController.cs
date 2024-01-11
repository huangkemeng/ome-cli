using Microsoft.AspNetCore.Authorization;
using SJ.Node.Cli.Api.Controllers.Bases;
using SJ.Node.Cli.Api.Primary.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace SJ.Node.Cli.Api.Controllers;

public class UserController : CliBaseController
{
    /// <summary>
    /// 用户登录
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginCommand command,
        CancellationToken cancellationToken)
    {
        var response = await Mediator.SendAsync<LoginCommand, LoginResponse>(command, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// 修改用户状态
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("status/change")]
    [ProducesResponseType(typeof(OkResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeUserStatus(ChangeUserStatusCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    ///  注册用户
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("register")]
    [ProducesResponseType(typeof(OkResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> RegisterUser(RegisterUserCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }

    /// <summary>
    ///  修改用户密码
    /// </summary>
    /// <param name="command"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("password/change")]
    [ProducesResponseType(typeof(OkResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangePassword(ChangePasswordCommand command,
        CancellationToken cancellationToken)
    {
        await Mediator.SendAsync(command, cancellationToken);
        return Ok();
    }
}