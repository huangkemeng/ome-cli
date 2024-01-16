using Mediator.Net.Contracts;
using SJ.Node.Cli.Api.Primary.Contracts.Bases;

namespace SJ.Node.Cli.Api.Primary.Contracts;

public interface
    IGetSingleTemplateDetailContract : IRequestContract<GetSingleTemplateDetailRequest, GetSingleTemplateDetailResponse>
{
}

public class GetSingleTemplateDetailRequest : IRequest
{
    public Guid TemplateId { get; set; }
}

public class GetSingleTemplateDetailResponse : IResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string GitUrl { get; set; }
    public string? Replaced { get; set; }
    public string? SetupScriptFileName { get; set; }
    public string? Label { get; set; }
    public bool IsPublic { get; set; }
}