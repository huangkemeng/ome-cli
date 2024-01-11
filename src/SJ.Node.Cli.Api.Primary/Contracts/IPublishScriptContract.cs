using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IPublishScriptContract : ICommandContract<PublishScriptCommand>
{
}

public class PublishScriptCommand : ICommand
{
    public Guid ScriptId { get; set; }
    public bool AllowOthersViewContent { get; set; }
    public bool IsPublish { get; set; }
}
