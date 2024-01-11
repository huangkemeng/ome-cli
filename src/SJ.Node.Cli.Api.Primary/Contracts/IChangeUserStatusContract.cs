using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IChangeUserStatusContract : ICommandContract<ChangeUserStatusCommand>
{
}

public class ChangeUserStatusCommand : ICommand
{
    public string Username { get; set; }
    public bool Enable { get; set; }
}