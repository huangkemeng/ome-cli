using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IViewScriptContentContract : IRequestContract<ViewScriptContentRequest,ViewScriptContentResponse>
{
}

public class ViewScriptContentRequest : IRequest
{
    public Guid ScriptId { get; set; }
}

public class ViewScriptContentResponse : IResponse
{
    public string Content { get; set; }
}