using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface IGetScriptListContract : IRequestContract<GetScriptListRequest, GetScriptListResponse>
{
}

public class GetScriptListRequest : IRequest
{
}

public class GetScriptListResponse : IResponse
{
    public List<GetScriptListInnerScriptDto> List { get; set; }
}

public class GetScriptListInnerScriptDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public string? Platform { get; set; }
    public string? Label { get; set; }
    public bool IsPublic { get; set; }
}