using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using Mediator.Net.Contracts;

namespace SJ.Node.Cli.Api.Primary.Contracts;

/// <summary>
///  用户登录
/// </summary>
public interface ILoginContract : ICommandContract<LoginCommand, LoginResponse>
{
    
}

public class LoginCommand : ICommand
{
    public string Username { get; set; }

    public string Password { get; set; }
}

public class LoginResponse : IResponse
{
    /// <summary>
    /// 访问凭证
    /// </summary>
    public string AccessToken { get; set; }

}