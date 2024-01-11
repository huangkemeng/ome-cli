using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IChangePasswordContract : ICommandContract<ChangePasswordCommand>
{
}

public class ChangePasswordCommand : ICommand
{
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}