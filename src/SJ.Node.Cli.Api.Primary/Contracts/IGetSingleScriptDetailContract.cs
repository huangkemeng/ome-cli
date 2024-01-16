using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;
using SJ.Node.Cli.Api.Primary.Entities;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface
    IGetSingleScriptDetailContract : IRequestContract<GetSingleScriptDetailRequest, GetSingleScriptDetailResponse>
{
}

public class GetSingleScriptDetailRequest : IRequest
{
    public Guid ScriptId { get; set; }
}

public class GetSingleScriptDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Content { get; set; }
    public string? Platform { get; set; }
    public string? Label { get; set; }
    public ScriptLanguageEnum Language { get; set; }
    public bool IsPublic { get; set; }
}