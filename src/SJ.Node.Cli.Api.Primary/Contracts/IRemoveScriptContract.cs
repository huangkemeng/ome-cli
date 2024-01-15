using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IRemoveScriptContract : ICommandContract<RemoveScriptCommand>
{
}

public class RemoveScriptCommand : ICommand
{
    public Guid ScriptId { get; set; }
}